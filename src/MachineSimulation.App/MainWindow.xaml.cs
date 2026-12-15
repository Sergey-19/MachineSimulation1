using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using MachineSimulation.Core;

namespace MachineSimulation.App;

public partial class MainWindow : Window
{
    private readonly SimulationEngine _engine = new();
    private readonly PipeServerHost _pipeServer;
    private readonly DispatcherTimer _simTimer;
    private DateTime _lastTick = DateTime.UtcNow;

    private readonly ObservableCollection<AxisViewItem> _axisItems = new();
    private readonly ObservableCollection<IoViewItem> _diItems = new();
    private readonly ObservableCollection<IoViewItem> _doItems = new();
    private readonly ObservableCollection<string> _apiLogs = new();

    public MainWindow()
    {
        InitializeComponent();

        AxesList.ItemsSource = _axisItems;
        DiList.ItemsSource = _diItems;
        DoList.ItemsSource = _doItems;
        ApiLogList.ItemsSource = _apiLogs;

        _engine.ApiLogged += line => Dispatcher.InvokeAsync(() =>
        {
            _apiLogs.Add(line);
            if (_apiLogs.Count > 120) _apiLogs.RemoveAt(0);
            if (_apiLogs.Count > 0) ApiLogList.ScrollIntoView(_apiLogs[^1]);
        });

        _pipeServer = new PipeServerHost(_engine);
        _pipeServer.ClientCountChanged += count => Dispatcher.InvokeAsync(() =>
        {
            PipeStatusText.Text = $"IPC Pipe: Listening ({count} client{(count == 1 ? "" : "s")})";
            PipeStatusText.Foreground = count > 0
                ? new SolidColorBrush(Color.FromRgb(52, 211, 153))
                : new SolidColorBrush(Color.FromRgb(148, 163, 184));
        });
        _pipeServer.Start();

        _simTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _simTimer.Tick += SimTimer_Tick;
        _simTimer.Start();

        Closed += (_, _) =>
        {
            _simTimer.Stop();
            _pipeServer.Dispose();
        };
    }

    private void SimTimer_Tick(object? sender, EventArgs e)
    {
        var now = DateTime.UtcNow;
        double dt = Math.Clamp((now - _lastTick).TotalSeconds, 0.005, 0.1);
        _lastTick = now;

        _engine.Step(dt);
        var snap = _engine.GetSnapshot();

        if (MachineTabs.SelectedIndex != (int)snap.ActiveMachine)
        {
            MachineTabs.SelectedIndex = (int)snap.ActiveMachine;
        }

        TxtStatusBanner.Text = snap.StatusMessage;
        BtnEStop.IsChecked = snap.EStopActive;

        Canvas targetCanvas = snap.ActiveMachine switch
        {
            MachineType.VitmeSingleAxis => CanvasVitme,
            MachineType.PickAndPlace => CanvasPickPlace,
            MachineType.ConveyorSorter => CanvasConveyor,
            MachineType.MoldingInspection => CanvasMolding,
            MachineType.MoldingAutoLine => CanvasMoldingAuto,
            _ => CanvasVitme
        };

        MachineCanvasRenderer.Render(targetCanvas, _engine.ActiveScenario);
        UpdateMoldingPanel();
        UpdateMoldingAutoPanel();
        UpdateSidePanels(snap);
    }

    private void UpdateMoldingAutoPanel()
    {
        if (_engine.ActiveScenario is not MoldingAutoLineScenario a) return;

        bool autoOn = a.DigitalOutputs[3].Value;
        BtnAutoLineToggle.Content = autoOn ? "Tạm dừng Auto Line" : "Chạy Auto Line";
        BtnAutoLineToggle.Background = autoOn
            ? new SolidColorBrush(Color.FromRgb(22, 163, 74))
            : new SolidColorBrush(Color.FromRgb(71, 85, 105));

        UpdateJigText(TxtAutoJig1Result, a.Jigs[0]);
        UpdateJigText(TxtAutoJig2Result, a.Jigs[1]);
        UpdateJigText(TxtAutoJig3Result, a.Jigs[2]);
        UpdateJigText(TxtAutoJig4Result, a.Jigs[3]);
    }

    private void UpdateMoldingPanel()
    {
        if (_engine.ActiveScenario is not MoldingInspectionScenario m) return;

        BtnMolding1.IsChecked = m.DigitalInputs[0].Value;
        BtnMolding2.IsChecked = m.DigitalInputs[1].Value;
        BtnMolding3.IsChecked = m.DigitalInputs[2].Value;

        UpdateJigText(TxtJig1Result, m.Jigs[0]);
        UpdateJigText(TxtJig2Result, m.Jigs[1]);
        UpdateJigText(TxtJig3Result, m.Jigs[2]);
        UpdateJigText(TxtJig4Result, m.Jigs[3]);
    }

    private static void UpdateJigText(TextBlock tb, MoldingJigState jig)
    {
        tb.Text = $"JIG #{jig.JigNumber}: {jig.ResultNote}";
        tb.Foreground = jig.Status switch
        {
            JigInspectionStatus.Ok => Brushes.LightGreen,
            JigInspectionStatus.Ng => Brushes.Salmon,
            JigInspectionStatus.Scanning => Brushes.DeepSkyBlue,
            _ => Brushes.LightGray
        };
    }

    private void UpdateSidePanels(MachineSnapshot snap)
    {
        SyncCollection(_axisItems, snap.Axes.Count, i =>
        {
            var a = snap.Axes[i];
            return new AxisViewItem
            {
                Name = a.Name,
                PositionText = $"{a.PositionMm:F1} mm",
                StateText = $"Servo: {(a.IsServoOn ? "ON" : "OFF")} | Homed: {(a.IsHomed ? "YES" : "NO")} | {(a.IsMoving ? "MOVING" : "IDLE")}"
            };
        });

        SyncCollection(_diItems, snap.DigitalInputs.Count, i =>
        {
            var d = snap.DigitalInputs[i];
            return new IoViewItem
            {
                Channel = d.Channel,
                DisplayLabel = $"DI {d.Channel}: {d.Name}",
                Description = d.Description,
                StateLabel = d.Value ? "ON" : "OFF",
                LedBrush = d.Value ? Brushes.LimeGreen : Brushes.DimGray,
                ToggleText = d.Value ? "ON" : "OFF"
            };
        });

        SyncCollection(_doItems, snap.DigitalOutputs.Count, i =>
        {
            var d = snap.DigitalOutputs[i];
            return new IoViewItem
            {
                Channel = d.Channel,
                DisplayLabel = $"DO {d.Channel}: {d.Name}",
                Description = d.Description,
                StateLabel = d.Value ? "ON" : "OFF",
                LedBrush = d.Value ? Brushes.DodgerBlue : Brushes.DimGray,
                ToggleText = d.Value ? "Turn OFF" : "Turn ON"
            };
        });
    }

    private static void SyncCollection<T>(ObservableCollection<T> target, int count, Func<int, T> factory)
    {
        while (target.Count > count) target.RemoveAt(target.Count - 1);
        for (int i = 0; i < count; i++)
        {
            var item = factory(i);
            if (i < target.Count) target[i] = item;
            else target.Add(item);
        }
    }

    private void MachineTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source != MachineTabs) return;
        if (MachineTabs.SelectedIndex >= 0 && Enum.IsDefined(typeof(MachineType), MachineTabs.SelectedIndex))
        {
            _engine.SelectMachine((MachineType)MachineTabs.SelectedIndex);
        }
    }

    private void BtnReset_Click(object sender, RoutedEventArgs e) => _engine.ResetActiveMachine();

    private void BtnEStop_Click(object sender, RoutedEventArgs e) =>
        _engine.ToggleEStop(BtnEStop.IsChecked == true);

    private void BtnServoOnAll_Click(object sender, RoutedEventArgs e)
    {
        int count = _engine.GetSnapshot().Axes.Count;
        for (int i = 0; i < count; i++)
        {
            _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ServoOn, Axis = i });
        }
    }

    private void BtnHome0_Click(object sender, RoutedEventArgs e) =>
        _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.Home, Axis = 0, Value1 = 100 });

    private void BtnJogMinus50_Click(object sender, RoutedEventArgs e) =>
        _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveJogMinus, Axis = 0, Value1 = 50, Value2 = 100 });

    private void BtnJogPlus50_Click(object sender, RoutedEventArgs e) =>
        _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveJogPlus, Axis = 0, Value1 = 50, Value2 = 100 });

    private void BtnJogPlus200_Click(object sender, RoutedEventArgs e) =>
        _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveJogPlus, Axis = 0, Value1 = 200, Value2 = 100 });

    private void BtnCustomAction_Click(object sender, RoutedEventArgs e)
    {
        var active = _engine.ActiveScenario;
        if (active is PickAndPlaceScenario) _engine.TriggerCustomAction("SpawnPart");
        else if (active is ConveyorSorterScenario) _engine.TriggerCustomAction("SpawnNG");
        else if (active is MoldingInspectionScenario) _engine.TriggerCustomAction("LoadAllJigs");
        else if (active is MoldingAutoLineScenario) _engine.TriggerCustomAction("SpawnNgPair");
    }

    private void BtnAutoLineToggle_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("ToggleAutoLine");

    private void BtnAutoLineSpawnOk_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("SpawnOkPair");

    private void BtnAutoLineSpawnNg_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("SpawnNgPair");

    private void BtnAutoApplySpec_Click(object sender, RoutedEventArgs e)
    {
        if (_engine.ActiveScenario is not MoldingAutoLineScenario a) return;
        if (TryParseSpecInputs(TxtAutoSpecHMin.Text, TxtAutoSpecHMax.Text, TxtAutoSpecWMin.Text, TxtAutoSpecWMax.Text,
            out double hMin, out double hMax, out double wMin, out double wMax))
        {
            a.UpdateSpec(hMin, hMax, wMin, wMax);
            a.StatusMessage = $"Đã cập nhật SPEC Bài 5: Cao [{a.Spec.HeightMinMm:F2}..{a.Spec.HeightMaxMm:F2}]mm, Rộng [{a.Spec.WidthMinMm:F2}..{a.Spec.WidthMaxMm:F2}]mm";
        }
    }

    private void BtnMoldingBtn_Click(object sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton tb && int.TryParse(tb.Tag?.ToString(), out int ch))
        {
            _engine.SetDigitalInputManual(ch, tb.IsChecked == true);
        }
    }

    private void BtnMolding12_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("PressBtn12");

    private void BtnMolding23_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("PressBtn23");

    private void BtnMoldingLoad_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("LoadAllJigs");

    private void BtnMoldingLoadNg_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("LoadAllWithNg");

    private void BtnMoldingUnload_Click(object sender, RoutedEventArgs e) =>
        _engine.TriggerCustomAction("UnloadAll");

    private void BtnApplySpec_Click(object sender, RoutedEventArgs e)
    {
        if (_engine.ActiveScenario is not MoldingInspectionScenario m) return;

        if (TryParseSpecInputs(TxtSpecHMin.Text, TxtSpecHMax.Text, TxtSpecWMin.Text, TxtSpecWMax.Text,
            out double hMin, out double hMax, out double wMin, out double wMax))
        {
            m.UpdateSpec(hMin, hMax, wMin, wMax);
            m.StatusMessage = $"Đã cập nhật SPEC: Cao [{m.Spec.HeightMinMm:F2}..{m.Spec.HeightMaxMm:F2}]mm, Rộng [{m.Spec.WidthMinMm:F2}..{m.Spec.WidthMaxMm:F2}]mm";
        }
    }

    private static bool TryParseSpecInputs(
        string sHMin, string sHMax, string sWMin, string sWMax,
        out double hMin, out double hMax, out double wMin, out double wMax)
    {
        hMin = hMax = wMin = wMax = 0;
        if (double.TryParse(sHMin, NumberStyles.Float, CultureInfo.InvariantCulture, out hMin) &&
            double.TryParse(sHMax, NumberStyles.Float, CultureInfo.InvariantCulture, out hMax) &&
            double.TryParse(sWMin, NumberStyles.Float, CultureInfo.InvariantCulture, out wMin) &&
            double.TryParse(sWMax, NumberStyles.Float, CultureInfo.InvariantCulture, out wMax))
        {
            return true;
        }

        MessageBox.Show("Giá trị SPEC không hợp lệ. Vui lòng nhập số thập phân (vd: 0.38).", "SPEC", MessageBoxButton.OK, MessageBoxImage.Warning);
        return false;
    }

    private void BtnToggleDo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: int ch })
        {
            var cur = _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDO, Channel = ch });
            _engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = ch, BitValue = !cur.BoolValue });
        }
    }

    private sealed class AxisViewItem
    {
        public string Name { get; set; } = string.Empty;
        public string PositionText { get; set; } = string.Empty;
        public string StateText { get; set; } = string.Empty;
    }

    private sealed class IoViewItem
    {
        public int Channel { get; set; }
        public string DisplayLabel { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string StateLabel { get; set; } = string.Empty;
        public Brush LedBrush { get; set; } = Brushes.Gray;
        public string ToggleText { get; set; } = string.Empty;
    }
}
