using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MachineSimulation.Core;

namespace MachineSimulation.App;

public static class MachineCanvasRenderer
{
    private static readonly Brush BgDark = new SolidColorBrush(Color.FromRgb(24, 28, 36));
    private static readonly Brush FrameMetal = new SolidColorBrush(Color.FromRgb(78, 88, 104));
    private static readonly Brush RailSteel = new SolidColorBrush(Color.FromRgb(148, 163, 184));
    private static readonly Brush MotorBlue = new SolidColorBrush(Color.FromRgb(37, 99, 235));
    private static readonly Brush CarriageOrange = new SolidColorBrush(Color.FromRgb(249, 115, 22));
    private static readonly Brush SensorOff = new SolidColorBrush(Color.FromRgb(71, 85, 105));
    private static readonly Brush SensorOn = new SolidColorBrush(Color.FromRgb(34, 197, 94));
    private static readonly Brush SensorAlert = new SolidColorBrush(Color.FromRgb(239, 68, 68));
    private static readonly Brush PartGoodBrush = new SolidColorBrush(Color.FromRgb(16, 185, 129));
    private static readonly Brush PartNgBrush = new SolidColorBrush(Color.FromRgb(239, 68, 68));
    private static readonly Brush TextLight = new SolidColorBrush(Color.FromRgb(226, 232, 240));
    private static readonly Brush TextMuted = new SolidColorBrush(Color.FromRgb(148, 163, 184));

    public static void Render(Canvas canvas, IMachineScenario scenario)
    {
        canvas.Children.Clear();
        double w = canvas.ActualWidth > 100 ? canvas.ActualWidth : 760;
        double h = canvas.ActualHeight > 100 ? canvas.ActualHeight : 420;

        switch (scenario)
        {
            case VitmeSingleAxisScenario vitme:
                RenderVitme(canvas, w, h, vitme);
                break;
            case PickAndPlaceScenario pnp:
                RenderPickAndPlace(canvas, w, h, pnp);
                break;
            case ConveyorSorterScenario conv:
                RenderConveyor(canvas, w, h, conv);
                break;
            case MoldingInspectionScenario molding:
                RenderMoldingInspection(canvas, w, h, molding);
                break;
            case MoldingAutoLineScenario autoLine:
                RenderMoldingAutoLine(canvas, w, h, autoLine);
                break;
        }
    }

    private static void RenderVitme(Canvas c, double w, double h, VitmeSingleAxisScenario s)
    {
        var ax = s.Axes[0];
        double marginLeft = 110;
        double marginRight = 60;
        double trackWidth = Math.Max(200, w - marginLeft - marginRight);
        double centerY = h * 0.48;

        double MmToX(double mm) => marginLeft + (mm / ax.MaxMm) * trackWidth;

        // Motor housing
        AddRect(c, marginLeft - 72, centerY - 28, 68, 56, MotorBlue, Brushes.White, 1, 4);
        AddText(c, "SERVO\nAXIS 0", marginLeft - 64, centerY - 16, 11, TextLight, FontWeights.Bold);

        // Ballscrew base rail
        AddRect(c, marginLeft - 4, centerY - 14, trackWidth + 8, 28, FrameMetal, RailSteel, 1, 3);
        AddLine(c, marginLeft, centerY, marginLeft + trackWidth, centerY, RailSteel, 4);

        // Screw threads
        for (double x = marginLeft + 8; x < marginLeft + trackWidth; x += 14)
        {
            AddLine(c, x, centerY - 5, x + 5, centerY + 5, Brushes.LightSlateGray, 1.5);
        }

        // Ruler ticks 0..300mm
        for (int mm = 0; mm <= 300; mm += 50)
        {
            double tx = MmToX(mm);
            AddLine(c, tx, centerY + 24, tx, centerY + 34, TextMuted, 1.5);
            AddText(c, $"{mm}", tx - 10, centerY + 37, 11, TextMuted);
        }

        // Sensors along the rail
        DrawSensorMarker(c, MmToX(0), centerY - 38, "X_HOME (DI0)", s.DigitalInputs[0].Value);
        DrawSensorMarker(c, MmToX(0), centerY + 62, "LIM- (DI1)", s.DigitalInputs[1].Value);
        DrawSensorMarker(c, MmToX(100), centerY - 38, "POS_100 (DI3)", s.DigitalInputs[3].Value);
        DrawSensorMarker(c, MmToX(200), centerY - 38, "POS_200 (DI4)", s.DigitalInputs[4].Value);
        DrawSensorMarker(c, MmToX(300), centerY - 38, "LIM+ (DI2)", s.DigitalInputs[2].Value);

        // Moving carriage
        double cx = MmToX(ax.PositionMm);
        AddRect(c, cx - 22, centerY - 24, 44, 48, CarriageOrange, Brushes.White, 1.5, 4);
        AddText(c, $"{ax.PositionMm:F1} mm", cx - 26, centerY - 46, 12, Brushes.Yellow, FontWeights.Bold);

        // Lamps
        DrawLamp(c, w - 130, 20, "RUN (DO0)", s.DigitalOutputs[0].Value, SensorOn);
        DrawLamp(c, w - 130, 50, "ALARM (DO1)", s.DigitalOutputs[1].Value, SensorAlert);
    }

    private static void RenderPickAndPlace(Canvas c, double w, double h, PickAndPlaceScenario s)
    {
        var axX = s.Axes[0];
        var axZ = s.Axes[1];

        double marginLeft = 70;
        double marginRight = 70;
        double gantryWidth = Math.Max(260, w - marginLeft - marginRight);
        double gantryTopY = 55;
        double baseFloorY = h - 75;
        double zMaxPx = Math.Max(100, baseFloorY - gantryTopY - 45);

        double MmToX(double mm) => marginLeft + (mm / axX.MaxMm) * gantryWidth;
        double MmToZ(double mm) => gantryTopY + 18 + (mm / axZ.MaxMm) * zMaxPx;

        // Gantry pillars & X beam
        AddRect(c, marginLeft - 14, gantryTopY, 14, baseFloorY - gantryTopY + 10, FrameMetal, RailSteel, 1, 2);
        AddRect(c, marginLeft + gantryWidth, gantryTopY, 14, baseFloorY - gantryTopY + 10, FrameMetal, RailSteel, 1, 2);
        AddRect(c, marginLeft - 14, gantryTopY - 10, gantryWidth + 28, 22, FrameMetal, RailSteel, 1, 3);
        AddLine(c, marginLeft, gantryTopY + 1, marginLeft + gantryWidth, gantryTopY + 1, RailSteel, 3);

        // Base table
        AddRect(c, marginLeft - 20, baseFloorY, gantryWidth + 40, 16, FrameMetal, RailSteel, 1, 2);

        // Pick Station (X=60)
        double pickPx = MmToX(PickAndPlaceScenario.PickX);
        AddRect(c, pickPx - 28, baseFloorY - 12, 56, 12, MotorBlue, Brushes.White, 1, 2);
        AddText(c, "PICK (60mm)", pickPx - 34, baseFloorY + 20, 11, TextLight);
        DrawSensorMarker(c, pickPx, baseFloorY + 42, "PART_PICK (DI2)", s.DigitalInputs[2].Value);

        // Place Station (X=320) + Clamp Cylinder
        double placePx = MmToX(PickAndPlaceScenario.PlaceX);
        AddRect(c, placePx - 28, baseFloorY - 12, 56, 12, PartGoodBrush, Brushes.White, 1, 2);
        AddText(c, "PLACE (320mm)", placePx - 38, baseFloorY + 20, 11, TextLight);
        DrawSensorMarker(c, placePx, baseFloorY + 42, "PART_PLACE (DI4)", s.DigitalInputs[4].Value);

        // Clamp cylinder on Place station
        double clampExt = s.Cylinders[0].PositionNormalized * 18.0;
        AddRect(c, placePx + 34, baseFloorY - 26, 26, 14, FrameMetal, Brushes.White, 1, 2);
        AddRect(c, placePx + 34 - clampExt, baseFloorY - 22, 10 + clampExt, 6, CarriageOrange, Brushes.White, 1, 1);

        // X Carriage & Z Axis rod
        double headX = MmToX(axX.PositionMm);
        double tipY = MmToZ(axZ.PositionMm);

        AddRect(c, headX - 20, gantryTopY - 14, 40, 28, CarriageOrange, Brushes.White, 1.5, 4);
        AddLine(c, headX, gantryTopY + 14, headX, tipY - 10, RailSteel, 6);

        // Vacuum suction cup
        bool vacOn = s.DigitalOutputs[0].Value;
        AddRect(c, headX - 12, tipY - 10, 24, 10, vacOn ? Brushes.Cyan : FrameMetal, Brushes.White, 1, 2);
        AddText(c, $"X:{axX.PositionMm:F0} Z:{axZ.PositionMm:F0}", headX - 38, gantryTopY - 34, 11, Brushes.Yellow, FontWeights.Bold);

        // Workpiece (at Pick, in Gripper, or at Place)
        if (s.PartAtPick)
        {
            AddRect(c, pickPx - 16, baseFloorY - 30, 32, 18, Brushes.Gold, Brushes.White, 1.5, 2);
        }
        else if (s.PartInGripper)
        {
            AddRect(c, headX - 16, tipY, 32, 18, Brushes.Gold, Brushes.White, 1.5, 2);
        }
        else if (s.PartAtPlace)
        {
            AddRect(c, placePx - 16, baseFloorY - 30, 32, 18, Brushes.Gold, Brushes.White, 1.5, 2);
        }

        // Top-right status lamps
        DrawLamp(c, w - 150, 14, "VACUUM_OK (DI3)", s.DigitalInputs[3].Value, Brushes.Cyan);
    }

    private static void RenderConveyor(Canvas c, double w, double h, ConveyorSorterScenario s)
    {
        double marginLeft = 50;
        double marginRight = 90;
        double beltWidth = Math.Max(260, w - marginLeft - marginRight);
        double beltY = h * 0.56;
        double beltHeight = 56;

        double MmToX(double mm) => marginLeft + (mm / ConveyorSorterScenario.BeltLengthMm) * beltWidth;

        // Conveyor frame
        AddRect(c, marginLeft, beltY, beltWidth, beltHeight, new SolidColorBrush(Color.FromRgb(45, 55, 72)), RailSteel, 2, 6);

        // Moving belt cleats
        double offset = s.BeltOffsetVisual;
        for (double x = marginLeft + offset; x < marginLeft + beltWidth - 4; x += 24)
        {
            AddLine(c, x, beltY + 4, x, beltY + beltHeight - 4, new SolidColorBrush(Color.FromRgb(71, 85, 105)), 2);
        }

        // GOOD Bin at right end
        AddRect(c, marginLeft + beltWidth + 8, beltY - 6, 68, beltHeight + 12, new SolidColorBrush(Color.FromRgb(6, 78, 59)), PartGoodBrush, 1.5, 4);
        AddText(c, $"GOOD\n  {s.GoodCount}", marginLeft + beltWidth + 18, beltY + 8, 12, TextLight, FontWeights.Bold);

        // NG Bin below sort zone
        double sortX = MmToX(ConveyorSorterScenario.SortZoneX);
        AddRect(c, sortX - 38, beltY + beltHeight + 28, 76, 52, new SolidColorBrush(Color.FromRgb(127, 29, 29)), PartNgBrush, 1.5, 4);
        AddText(c, $"NG BIN\n   {s.NgCount}", sortX - 24, beltY + beltHeight + 36, 12, TextLight, FontWeights.Bold);

        // Pusher Cylinder above sort zone
        double cylTop = beltY - 95;
        double strokePx = s.Cylinders[0].PositionNormalized * 75.0;
        AddRect(c, sortX - 18, cylTop, 36, 36, MotorBlue, Brushes.White, 1.5, 3);
        AddText(c, "PUSHER", sortX - 24, cylTop - 18, 11, TextLight, FontWeights.Bold);
        // Piston rod + plate
        AddRect(c, sortX - 4, cylTop + 36, 8, 16 + strokePx, RailSteel, Brushes.White, 1, 0);
        AddRect(c, sortX - 16, cylTop + 52 + strokePx, 32, 8, CarriageOrange, Brushes.White, 1, 2);

        // Sensors
        DrawSensorMarker(c, MmToX(ConveyorSorterScenario.EntrySensorX), beltY - 22, "ENTRY (DI0)", s.DigitalInputs[0].Value);
        DrawSensorMarker(c, sortX - 34, beltY - 22, "SORT (DI1)", s.DigitalInputs[1].Value);
        DrawSensorMarker(c, sortX + 34, beltY - 22, "IS_NG (DI2)", s.DigitalInputs[2].Value, SensorAlert);
        DrawSensorMarker(c, MmToX(ConveyorSorterScenario.ExitSensorX), beltY - 22, "EXIT (DI5)", s.DigitalInputs[5].Value);

        // Parts on conveyor
        foreach (var part in s.Parts)
        {
            double px = MmToX(part.XMm);
            double py = beltY + 14 + part.YOffsetMm;
            Brush fill = part.IsNg ? PartNgBrush : PartGoodBrush;
            AddRect(c, px - 14, py, 28, 28, fill, Brushes.White, 1.5, 4);
            AddText(c, part.IsNg ? "NG" : "OK", px - 9, py + 6, 10, Brushes.White, FontWeights.Bold);
        }

        // Belt motor status
        DrawLamp(c, 16, 16, "CONVEYOR (DO0)", s.DigitalOutputs[0].Value, SensorOn);
        DrawLamp(c, 150, 16, "PUSHER_EXT (DI4)", s.DigitalInputs[4].Value, CarriageOrange);
    }

    private static void RenderMoldingInspection(Canvas c, double w, double h, MoldingInspectionScenario s)
    {
        double frameLeft = 36;
        double frameRight = w - 24;
        double frameTop = 14;
        double frameBottom = h - 14;
        double frameW = Math.Max(360, frameRight - frameLeft);
        double frameH = Math.Max(300, frameBottom - frameTop);

        double xMarginL = frameLeft + 54;
        double xMarginR = frameRight - 42;
        double trackW = Math.Max(260, xMarginR - xMarginL);

        double yPartition = frameTop + frameH * 0.56;
        double visionCenterPx = frameTop + 88;
        double loadCenterPx = yPartition + (frameBottom - 44 - yPartition) * 0.48;

        double MmToX(double mm) => xMarginL + (mm / MoldingInspectionScenario.CameraMaxX) * trackW;
        double MmToY(double mm) => loadCenterPx - (mm / MoldingInspectionScenario.VisionCenterY) * (loadCenterPx - visionCenterPx);
        double ScaleY(double dMm) => (dMm / MoldingInspectionScenario.VisionCenterY) * (loadCenterPx - visionCenterPx);
        double ScaleX(double dMm) => (dMm / MoldingInspectionScenario.CameraMaxX) * trackW;

        // Outer Machine Enclosure
        AddRect(c, frameLeft, frameTop, frameW, frameH, new SolidColorBrush(Color.FromRgb(20, 26, 36)), RailSteel, 2, 4);

        // Zone Labels
        AddText(c, "BUỒNG KIỂM TRA", frameLeft + 8, frameTop + 6, 10.5, TextMuted, FontWeights.Bold);
        AddText(c, "VỊ TRÍ NHẬN / TRẢ HÀNG", frameLeft + 8, yPartition + 6, 10.5, TextMuted, FontWeights.Bold);

        // Spec & Counter header (top-right inside frame)
        string specStr = $"SPEC H:{s.Spec.HeightMinMm:F2}..{s.Spec.HeightMaxMm:F2} | W:{s.Spec.WidthMinMm:F2}..{s.Spec.WidthMaxMm:F2}";
        AddText(c, specStr, frameRight - 270, frameTop + 6, 10.5, TextMuted);
        AddText(c, $"OK: {s.GoodCount}", frameRight - 110, frameTop + 21, 11, PartGoodBrush, FontWeights.Bold);
        AddText(c, $"NG: {s.NgCount}", frameRight - 55, frameTop + 21, 11, PartNgBrush, FontWeights.Bold);

        // Partition line ("Vách ngăn buồng kiểm tra với bên ngoài")
        AddLine(c, frameLeft + 2, yPartition, frameRight - 2, yPartition, new SolidColorBrush(Color.FromRgb(234, 179, 8)), 2);
        AddText(c, "Vách ngăn buồng kiểm tra", frameLeft + 10, yPartition - 16, 10, new SolidColorBrush(Color.FromRgb(250, 204, 21)));

        // Center divider dashed line
        double midX = (xMarginL + xMarginR) * 0.5;
        var divider = new Line
        {
            X1 = midX,
            Y1 = frameTop + 28,
            X2 = midX,
            Y2 = frameBottom - 40,
            Stroke = new SolidColorBrush(Color.FromRgb(71, 85, 105)),
            StrokeThickness = 1.2,
            StrokeDashArray = new DoubleCollection { 5, 4 }
        };
        c.Children.Add(divider);

        // Y1 & Y2 Rails
        double yRailTop = MmToY(255);
        double yRailBot = MmToY(-22);
        double y1AxisX = MmToX(150);
        double y2AxisX = MmToX(450);

        AddRect(c, y1AxisX - 5, yRailTop, 10, yRailBot - yRailTop, FrameMetal, RailSteel, 1, 2);
        AddText(c, "Trục Y1", y1AxisX + 8, yPartition + 18, 10, TextMuted);

        AddRect(c, y2AxisX - 5, yRailTop, 10, yRailBot - yRailTop, FrameMetal, RailSteel, 1, 2);
        AddText(c, "Trục Y2", y2AxisX + 8, yPartition + 18, 10, TextMuted);

        // Draw Stage 1 (Giá đỡ 1) and Stage 2 (Giá đỡ 2)
        DrawMoldingStage(c, s.Jigs, 1, 150.0, s.Axes[1].PositionMm,
            MoldingInspectionScenario.PanelHalfW, MoldingInspectionScenario.PanelHalfH,
            MmToX, MmToY, ScaleX, ScaleY);
        DrawMoldingStage(c, s.Jigs, 2, 450.0, s.Axes[2].PositionMm,
            MoldingInspectionScenario.PanelHalfW, MoldingInspectionScenario.PanelHalfH,
            MmToX, MmToY, ScaleX, ScaleY);

        // Trục X (Top horizontal camera rail)
        double xRailY = frameTop + 34;
        AddRect(c, xMarginL - 10, xRailY - 7, trackW + 20, 14, FrameMetal, RailSteel, 1, 3);
        AddLine(c, xMarginL, xRailY, xMarginR, xRailY, RailSteel, 2);
        AddText(c, "Trục X (Camera Vision)", xMarginL + 6, xRailY - 22, 10.5, TextLight, FontWeights.SemiBold);

        // 8 Red Sensors matching the machine layout
        double camX = s.Axes[0].PositionMm;
        // 4 Red dots along X below rail (above JIG #1..#4)
        for (int i = 0; i < 4; i++)
        {
            double sx = MmToX(MoldingInspectionScenario.JigXCenters[i]);
            bool nearCam = Math.Abs(camX - MoldingInspectionScenario.JigXCenters[i]) <= 22.0;
            DrawRedSensorDot(c, sx, xRailY + 18, nearCam, $"S{i + 1}");
        }
        // Y1 sensors (left side: chamber & load/unload)
        DrawRedSensorDot(c, frameLeft + 20, MmToY(205), s.DigitalInputs[4].Value, "Y1_IN");
        DrawRedSensorDot(c, frameLeft + 20, MmToY(0), s.DigitalInputs[3].Value, "Y1_OUT");
        // Y2 sensors (right side: chamber & load/unload)
        DrawRedSensorDot(c, frameRight - 20, MmToY(205), s.DigitalInputs[6].Value, "Y2_IN");
        DrawRedSensorDot(c, frameRight - 20, MmToY(0), s.DigitalInputs[5].Value, "Y2_OUT");

        // Camera Vision Carriage & Blue Focus Dot
        double camPx = MmToX(camX);
        AddRect(c, camPx - 14, xRailY - 12, 28, 24, MotorBlue, Brushes.White, 1.5, 4);
        AddLine(c, camPx, xRailY + 12, camPx, visionCenterPx, RailSteel, 3);

        // Camera Lens Reticle at VisionCenterY
        var lensRing = new Ellipse
        {
            Width = 24,
            Height = 24,
            Stroke = s.IsVisionScanning ? Brushes.Cyan : Brushes.White,
            StrokeThickness = s.IsVisionScanning ? 2.0 : 1.2,
            Fill = new SolidColorBrush(Color.FromArgb(40, 56, 189, 248))
        };
        Canvas.SetLeft(lensRing, camPx - 12);
        Canvas.SetTop(lensRing, visionCenterPx - 12);
        c.Children.Add(lensRing);
        AddLine(c, camPx - 12, visionCenterPx, camPx + 12, visionCenterPx, Brushes.LightSkyBlue, 1);
        AddLine(c, camPx, visionCenterPx - 12, camPx, visionCenterPx + 12, Brushes.LightSkyBlue, 1);

        // Blue Vision Focus Dot (chấm tròn màu xanh dương)
        var focusDot = new Ellipse
        {
            Width = 10,
            Height = 10,
            Fill = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
            Stroke = Brushes.Cyan,
            StrokeThickness = 1.5
        };
        Canvas.SetLeft(focusDot, camPx - 5);
        Canvas.SetTop(focusDot, visionCenterPx - 5);
        c.Children.Add(focusDot);
        AddText(c, $"CAM X:{camX:F0}", camPx - 26, xRailY - 24, 10, Brushes.Cyan, FontWeights.Bold);

        // 3 Green Operator Buttons at bottom
        double btnY = frameBottom - 24;
        DrawPanelButton(c, frameLeft + 52, btnY, "Button 1", s.DigitalInputs[0].Value);
        DrawPanelButton(c, midX, btnY, "Button 2", s.DigitalInputs[1].Value);
        DrawPanelButton(c, frameRight - 52, btnY, "Button 3", s.DigitalInputs[2].Value);
    }

    private static void RenderMoldingAutoLine(Canvas c, double w, double h, MoldingAutoLineScenario s)
    {
        double frameLeft = 36;
        double frameRight = w - 24;
        double frameTop = 10;
        double frameBottom = h - 76;
        double frameW = Math.Max(360, frameRight - frameLeft);
        double frameH = Math.Max(260, frameBottom - frameTop);

        double xMarginL = frameLeft + 50;
        double xMarginR = frameRight - 40;
        double trackW = Math.Max(260, xMarginR - xMarginL);

        double yPartition = frameTop + frameH * 0.57;
        double visionCenterPx = frameTop + 82;
        double loadCenterPx = yPartition + (frameBottom - 20 - yPartition) * 0.44;

        double MmToX(double mm) => xMarginL + (mm / MoldingAutoLineScenario.CameraMaxX) * trackW;
        double MmToY(double mm) => loadCenterPx - (mm / MoldingAutoLineScenario.VisionCenterY) * (loadCenterPx - visionCenterPx);
        double ScaleY(double dMm) => (dMm / MoldingAutoLineScenario.VisionCenterY) * (loadCenterPx - visionCenterPx);
        double ScaleX(double dMm) => (dMm / MoldingAutoLineScenario.CameraMaxX) * trackW;

        // Outer Chamber + Load/Unload Enclosure
        AddRect(c, frameLeft, frameTop, frameW, frameH, new SolidColorBrush(Color.FromRgb(20, 26, 36)), RailSteel, 2, 4);

        AddText(c, "BUỒNG KIỂM TRA", frameLeft + 8, frameTop + 5, 10, TextMuted, FontWeights.Bold);
        AddText(c, "VỊ TRÍ NHẬN / TRẢ HÀNG", frameLeft + 8, yPartition + 5, 10, TextMuted, FontWeights.Bold);

        string specStr = $"SPEC H:{s.Spec.HeightMinMm:F2}..{s.Spec.HeightMaxMm:F2} | W:{s.Spec.WidthMinMm:F2}..{s.Spec.WidthMaxMm:F2}";
        AddText(c, specStr, frameRight - 270, frameTop + 5, 10, TextMuted);
        AddText(c, $"OK: {s.GoodCount}", frameRight - 108, frameTop + 19, 10.5, PartGoodBrush, FontWeights.Bold);
        AddText(c, $"NG: {s.NgCount}", frameRight - 52, frameTop + 19, 10.5, PartNgBrush, FontWeights.Bold);

        // Partition line
        AddLine(c, frameLeft + 2, yPartition, frameRight - 2, yPartition, new SolidColorBrush(Color.FromRgb(234, 179, 8)), 2);
        AddText(c, "Vách ngăn buồng kiểm tra", frameLeft + 10, yPartition - 15, 9.5, new SolidColorBrush(Color.FromRgb(250, 204, 21)));

        // Center divider dashed line
        double midX = (xMarginL + xMarginR) * 0.5;
        c.Children.Add(new Line
        {
            X1 = midX,
            Y1 = frameTop + 26,
            X2 = midX,
            Y2 = frameBottom - 6,
            Stroke = new SolidColorBrush(Color.FromRgb(71, 85, 105)),
            StrokeThickness = 1.2,
            StrokeDashArray = new DoubleCollection { 5, 4 }
        });

        // Y1 & Y2 Rails
        double yRailTop = MmToY(255);
        double yRailBot = MmToY(-22);
        AddRect(c, MmToX(150) - 5, yRailTop, 10, yRailBot - yRailTop, FrameMetal, RailSteel, 1, 2);
        AddText(c, "Trục Y1", MmToX(150) + 8, yPartition + 16, 9.5, TextMuted);
        AddRect(c, MmToX(450) - 5, yRailTop, 10, yRailBot - yRailTop, FrameMetal, RailSteel, 1, 2);
        AddText(c, "Trục Y2", MmToX(450) + 8, yPartition + 16, 9.5, TextMuted);

        // Stages (Giá đỡ 1 & Giá đỡ 2)
        DrawMoldingStage(c, s.Jigs, 1, 150.0, s.Axes[1].PositionMm,
            MoldingAutoLineScenario.PanelHalfW, MoldingAutoLineScenario.PanelHalfH,
            MmToX, MmToY, ScaleX, ScaleY);
        DrawMoldingStage(c, s.Jigs, 2, 450.0, s.Axes[2].PositionMm,
            MoldingAutoLineScenario.PanelHalfW, MoldingAutoLineScenario.PanelHalfH,
            MmToX, MmToY, ScaleX, ScaleY);

        // Trục X (Camera Rail)
        double xRailY = frameTop + 32;
        AddRect(c, xMarginL - 10, xRailY - 6, trackW + 20, 12, FrameMetal, RailSteel, 1, 3);
        AddLine(c, xMarginL, xRailY, xMarginR, xRailY, RailSteel, 2);
        AddText(c, "Trục X (Camera Vision)", xMarginL + 6, xRailY - 21, 10, TextLight, FontWeights.SemiBold);

        // Red sensor dots in chamber & stages
        double camX = s.Axes[0].PositionMm;
        for (int i = 0; i < 4; i++)
        {
            double sx = MmToX(MoldingAutoLineScenario.JigXCenters[i]);
            bool nearCam = Math.Abs(camX - MoldingAutoLineScenario.JigXCenters[i]) <= 22.0;
            DrawRedSensorDot(c, sx, xRailY + 16, nearCam, $"S{i + 1}");
        }
        DrawRedSensorDot(c, frameLeft + 18, MmToY(205), s.DigitalInputs[3].Value, "Y1_IN");
        DrawRedSensorDot(c, frameLeft + 18, MmToY(0), s.DigitalInputs[2].Value, "Y1_OUT");
        DrawRedSensorDot(c, frameRight - 18, MmToY(205), s.DigitalInputs[5].Value, "Y2_IN");
        DrawRedSensorDot(c, frameRight - 18, MmToY(0), s.DigitalInputs[4].Value, "Y2_OUT");

        // Camera Vision & Blue Focus Dot
        double camPx = MmToX(camX);
        AddRect(c, camPx - 13, xRailY - 11, 26, 22, MotorBlue, Brushes.White, 1.5, 4);
        AddLine(c, camPx, xRailY + 11, camPx, visionCenterPx, RailSteel, 3);
        var lensRing = new Ellipse
        {
            Width = 22,
            Height = 22,
            Stroke = s.IsVisionScanning ? Brushes.Cyan : Brushes.White,
            StrokeThickness = s.IsVisionScanning ? 2.0 : 1.2,
            Fill = new SolidColorBrush(Color.FromArgb(40, 56, 189, 248))
        };
        Canvas.SetLeft(lensRing, camPx - 11);
        Canvas.SetTop(lensRing, visionCenterPx - 11);
        c.Children.Add(lensRing);
        AddLine(c, camPx - 11, visionCenterPx, camPx + 11, visionCenterPx, Brushes.LightSkyBlue, 1);
        AddLine(c, camPx, visionCenterPx - 11, camPx, visionCenterPx + 11, Brushes.LightSkyBlue, 1);

        var focusDot = new Ellipse
        {
            Width = 10,
            Height = 10,
            Fill = new SolidColorBrush(Color.FromRgb(37, 99, 235)),
            Stroke = Brushes.Cyan,
            StrokeThickness = 1.5
        };
        Canvas.SetLeft(focusDot, camPx - 5);
        Canvas.SetTop(focusDot, visionCenterPx - 5);
        c.Children.Add(focusDot);

        // ---- Bottom Conveyors ----
        double convTop = frameBottom + 8;
        double convH = 44;

        // Input Conveyor (Left: Băng tải cấp tấm panel)
        double inLeft = MmToX(15);
        double inRight = MmToX(285);
        double inW = inRight - inLeft;
        AddRect(c, inLeft, convTop, inW, convH, new SolidColorBrush(Color.FromRgb(38, 48, 66)), RailSteel, 1.5, 4);
        for (double cx = inLeft + s.InBeltOffsetVisual; cx < inRight - 4; cx += 24)
        {
            AddLine(c, cx, convTop + 3, cx, convTop + convH - 3, new SolidColorBrush(Color.FromRgb(64, 78, 98)), 1.5);
        }
        AddText(c, "Băng tải cấp tấm panel (cặp)", inLeft + 6, convTop + convH + 3, 9.5, TextLight);

        // 2 Red Sensors on Input Conveyor
        DrawRedSensorDot(c, MmToX(MoldingAutoLineScenario.InConvEntrySensorX), convTop + convH + 14, s.DigitalInputs[0].Value, "IN_ENTRY");
        DrawRedSensorDot(c, MmToX(MoldingAutoLineScenario.InConvPickX), convTop + convH + 14, s.DigitalInputs[1].Value, "IN_PICK");

        foreach (var pair in s.InputPairs)
        {
            DrawConveyorPair(c, MmToX(pair.CenterXMm), convTop + convH * 0.5, pair);
        }

        // Output Conveyor (Right: Băng tải nhận tấm panel sau khi Vision kiểm tra xong)
        double outLeft = MmToX(315);
        double outRight = MmToX(585);
        double outW = outRight - outLeft;
        AddRect(c, outLeft, convTop, outW, convH, new SolidColorBrush(Color.FromRgb(38, 48, 66)), RailSteel, 1.5, 4);
        for (double cx = outLeft + s.OutBeltOffsetVisual; cx < outRight - 4; cx += 24)
        {
            AddLine(c, cx, convTop + 3, cx, convTop + convH - 3, new SolidColorBrush(Color.FromRgb(64, 78, 98)), 1.5);
        }
        AddText(c, "Băng tải nhận tấm panel sau kiểm tra", outLeft + 10, convTop + convH + 3, 9.5, TextLight);

        foreach (var pair in s.OutputPairs)
        {
            DrawConveyorPair(c, MmToX(pair.CenterXMm), convTop + convH * 0.5, pair);
        }

        // ---- Articulated Robot Arm (Tay Robot) drawn above conveyors & stages ----
        double baseX = MmToX(MoldingAutoLineScenario.RobotParkX);
        double baseY = yPartition + (frameBottom - yPartition) * 0.65;
        double headX = MmToX(s.Axes[3].PositionMm);
        double headY = s.Axes[4].PositionMm <= -45.0
            ? convTop + convH * 0.5
            : MmToY(s.Axes[4].PositionMm);

        DrawArticulatedRobotArm(c, baseX, baseY, headX, headY, s.RobotHeldPair);
    }

    private static void DrawConveyorPair(Canvas c, double centerX, double centerY, ConveyorPanelPair pair)
    {
        DrawSingleMiniPanel(c, centerX - 11, centerY, pair.Left);
        DrawSingleMiniPanel(c, centerX + 11, centerY, pair.Right);
    }

    private static void DrawSingleMiniPanel(Canvas c, double cx, double cy, PanelSampleData panel)
    {
        Brush fill = panel.Status switch
        {
            JigInspectionStatus.Ok => new SolidColorBrush(Color.FromRgb(6, 78, 59)),
            JigInspectionStatus.Ng => new SolidColorBrush(Color.FromRgb(127, 29, 29)),
            _ => new SolidColorBrush(Color.FromRgb(51, 65, 85))
        };
        Brush border = panel.Status switch
        {
            JigInspectionStatus.Ok => PartGoodBrush,
            JigInspectionStatus.Ng => PartNgBrush,
            _ => Brushes.Gold
        };
        AddRect(c, cx - 8, cy - 15, 16, 30, fill, border, 1.5, 2);
        if (panel.Status == JigInspectionStatus.Ok || panel.Status == JigInspectionStatus.Ng)
        {
            AddText(c, panel.Status == JigInspectionStatus.Ok ? "OK" : "NG", cx - 7, cy - 6, 7.5, Brushes.White, FontWeights.Bold);
        }
    }

    private static void DrawArticulatedRobotArm(Canvas c, double baseX, double baseY, double headX, double headY, ConveyorPanelPair? heldPair)
    {
        // Compute 2-link elbow position with natural upward bend
        double dx = headX - baseX;
        double dy = headY - baseY;
        double dist = Math.Sqrt(dx * dx + dy * dy);
        double maxSpan = Math.Max(dist, 120.0);
        double l1 = maxSpan * 0.58;
        double l2 = maxSpan * 0.58;
        double clampedDist = Math.Clamp(dist, 10.0, l1 + l2 - 2.0);

        double cosAngle = Math.Clamp((l1 * l1 + clampedDist * clampedDist - l2 * l2) / (2 * l1 * clampedDist), -1.0, 1.0);
        double baseAngle = Math.Atan2(dy, dx);
        double bend = Math.Acos(cosAngle);
        double elbowAngle = baseAngle - bend;
        double elbowX = baseX + l1 * Math.Cos(elbowAngle);
        double elbowY = baseY + l1 * Math.Sin(elbowAngle);

        // Arm links
        AddLine(c, baseX, baseY, elbowX, elbowY, new SolidColorBrush(Color.FromRgb(203, 213, 225)), 8);
        AddLine(c, elbowX, elbowY, headX, headY, new SolidColorBrush(Color.FromRgb(148, 163, 184)), 6);

        // Base pedestal
        var pedestal = new Ellipse { Width = 28, Height = 28, Fill = FrameMetal, Stroke = Brushes.White, StrokeThickness = 1.5 };
        Canvas.SetLeft(pedestal, baseX - 14);
        Canvas.SetTop(pedestal, baseY - 14);
        c.Children.Add(pedestal);
        AddText(c, "Tay Robot", baseX - 24, baseY + 15, 9.5, TextLight, FontWeights.SemiBold);

        // Elbow joint
        var elbowDot = new Ellipse { Width = 14, Height = 14, Fill = CarriageOrange, Stroke = Brushes.White, StrokeThickness = 1.2 };
        Canvas.SetLeft(elbowDot, elbowX - 7);
        Canvas.SetTop(elbowDot, elbowY - 7);
        c.Children.Add(elbowDot);

        // Dual Gripper Head
        AddRect(c, headX - 20, headY - 6, 40, 10, MotorBlue, Brushes.White, 1.2, 2);
        AddRect(c, headX - 16, headY + 4, 10, 8, heldPair != null ? Brushes.Cyan : CarriageOrange, Brushes.White, 1, 1);
        AddRect(c, headX + 6, headY + 4, 10, 8, heldPair != null ? Brushes.Cyan : CarriageOrange, Brushes.White, 1, 1);

        if (heldPair != null)
        {
            DrawConveyorPair(c, headX, headY + 12, heldPair);
        }
    }

    private static void DrawMoldingStage(
        Canvas c,
        IReadOnlyList<MoldingJigState> jigs,
        int stageIndex,
        double stageCenterXMm,
        double stageYmm,
        double panelHalfW,
        double panelHalfH,
        Func<double, double> mmToX,
        Func<double, double> mmToY,
        Func<double, double> scaleX,
        Func<double, double> scaleY)
    {
        double halfStageW = scaleX(74);
        double halfStageH = scaleY(45);
        double cx = mmToX(stageCenterXMm);
        double cy = mmToY(stageYmm);

        // Stage Carrier Plate (Giá đỡ 1 / Giá đỡ 2)
        AddRect(c, cx - halfStageW, cy - halfStageH, halfStageW * 2, halfStageH * 2,
            new SolidColorBrush(Color.FromRgb(40, 50, 68)), RailSteel, 1.5, 4);
        AddText(c, $"Giá đỡ {stageIndex} (Y{stageIndex}:{stageYmm:F0})", cx - 42, cy + halfStageH - 16, 10, TextLight, FontWeights.SemiBold);

        int startJig = stageIndex == 1 ? 0 : 2;
        for (int j = startJig; j < startJig + 2; j++)
        {
            var jig = jigs[j];
            double jx = mmToX(jig.XCenterMm);
            double pw = scaleX(panelHalfW);
            double ph = scaleY(panelHalfH);

            // JIG Pocket
            AddRect(c, jx - pw - 4, cy - ph - 4, (pw + 4) * 2, (ph + 4) * 2,
                new SolidColorBrush(Color.FromRgb(22, 28, 38)), Brushes.SlateGray, 1, 3);

            if (jig.HasPanel)
            {
                Brush panelFill = jig.Status switch
                {
                    JigInspectionStatus.Ok => new SolidColorBrush(Color.FromRgb(6, 78, 59)),
                    JigInspectionStatus.Ng => new SolidColorBrush(Color.FromRgb(127, 29, 29)),
                    JigInspectionStatus.Scanning => new SolidColorBrush(Color.FromRgb(30, 58, 138)),
                    _ => new SolidColorBrush(Color.FromRgb(51, 65, 85))
                };
                Brush glueBorder = jig.Status switch
                {
                    JigInspectionStatus.Ok => PartGoodBrush,
                    JigInspectionStatus.Ng => PartNgBrush,
                    JigInspectionStatus.Scanning => Brushes.Cyan,
                    _ => Brushes.Gold
                };

                // Phone Screen Panel
                AddRect(c, jx - pw, cy - ph, pw * 2, ph * 2, panelFill, glueBorder, 2.2, 3);

                // Highlight scanned edges in bright blue/cyan during scanning
                if (jig.Status == JigInspectionStatus.Scanning)
                {
                    Brush scanLine = Brushes.DeepSkyBlue;
                    if ((jig.ScannedEdgesMask & 1) != 0) AddLine(c, jx - pw, cy - ph, jx + pw, cy - ph, scanLine, 3.2);
                    if ((jig.ScannedEdgesMask & 2) != 0) AddLine(c, jx + pw, cy - ph, jx + pw, cy + ph, scanLine, 3.2);
                    if ((jig.ScannedEdgesMask & 4) != 0) AddLine(c, jx + pw, cy + ph, jx - pw, cy + ph, scanLine, 3.2);
                    if ((jig.ScannedEdgesMask & 8) != 0) AddLine(c, jx - pw, cy + ph, jx - pw, cy - ph, scanLine, 3.2);
                }

                string badge = jig.Status switch
                {
                    JigInspectionStatus.Ok => "OK",
                    JigInspectionStatus.Ng => "NG",
                    JigInspectionStatus.Scanning => "SCAN",
                    _ => $"#{jig.JigNumber}"
                };
                AddText(c, badge, jx - 12, cy - 8, 10.5, Brushes.White, FontWeights.Bold);
            }

            AddText(c, $"JIG #{jig.JigNumber}", jx - 16, cy - ph - 17, 9.5, TextMuted);
        }
    }

    private static void DrawRedSensorDot(Canvas c, double x, double y, bool active, string label)
    {
        if (active)
        {
            var halo = new Ellipse
            {
                Width = 18,
                Height = 18,
                Fill = new SolidColorBrush(Color.FromArgb(90, 239, 68, 68))
            };
            Canvas.SetLeft(halo, x - 9);
            Canvas.SetTop(halo, y - 9);
            c.Children.Add(halo);
        }

        var dot = new Ellipse
        {
            Width = 11,
            Height = 11,
            Fill = active ? new SolidColorBrush(Color.FromRgb(239, 68, 68)) : new SolidColorBrush(Color.FromRgb(127, 29, 29)),
            Stroke = active ? Brushes.White : Brushes.DarkRed,
            StrokeThickness = 1
        };
        Canvas.SetLeft(dot, x - 5.5);
        Canvas.SetTop(dot, y - 5.5);
        c.Children.Add(dot);
        AddText(c, label, x - 14, y + 7, 8.5, active ? Brushes.White : TextMuted);
    }

    private static void DrawPanelButton(Canvas c, double x, double y, string label, bool pressed)
    {
        AddRect(c, x - 16, y - 14, 32, 28, new SolidColorBrush(Color.FromRgb(30, 41, 59)), RailSteel, 1, 3);
        var btn = new Ellipse
        {
            Width = 18,
            Height = 18,
            Fill = pressed ? Brushes.Lime : new SolidColorBrush(Color.FromRgb(22, 163, 74)),
            Stroke = pressed ? Brushes.White : Brushes.LightGreen,
            StrokeThickness = pressed ? 2 : 1
        };
        Canvas.SetLeft(btn, x - 9);
        Canvas.SetTop(btn, y - 9);
        c.Children.Add(btn);
        AddText(c, label, x - 20, y + 15, 9.5, pressed ? Brushes.Lime : TextLight, FontWeights.SemiBold);
    }

    private static void DrawSensorMarker(Canvas c, double x, double y, string label, bool active, Brush? activeBrush = null)
    {
        var fill = active ? (activeBrush ?? SensorOn) : SensorOff;
        var el = new Ellipse
        {
            Width = 12,
            Height = 12,
            Fill = fill,
            Stroke = Brushes.White,
            StrokeThickness = 1
        };
        Canvas.SetLeft(el, x - 6);
        Canvas.SetTop(el, y - 6);
        c.Children.Add(el);
        AddText(c, label, x - 26, y - 22, 10, active ? Brushes.White : TextMuted);
    }

    private static void DrawLamp(Canvas c, double x, double y, string label, bool on, Brush onBrush)
    {
        var el = new Ellipse
        {
            Width = 14,
            Height = 14,
            Fill = on ? onBrush : SensorOff,
            Stroke = Brushes.White,
            StrokeThickness = 1
        };
        Canvas.SetLeft(el, x);
        Canvas.SetTop(el, y);
        c.Children.Add(el);
        AddText(c, label, x + 20, y - 1, 11, on ? Brushes.White : TextMuted, FontWeights.SemiBold);
    }

    private static void AddRect(Canvas c, double x, double y, double w, double h, Brush fill, Brush stroke, double strokeThickness, double radius)
    {
        var r = new Rectangle
        {
            Width = Math.Max(0, w),
            Height = Math.Max(0, h),
            Fill = fill,
            Stroke = stroke,
            StrokeThickness = strokeThickness,
            RadiusX = radius,
            RadiusY = radius
        };
        Canvas.SetLeft(r, x);
        Canvas.SetTop(r, y);
        c.Children.Add(r);
    }

    private static void AddLine(Canvas c, double x1, double y1, double x2, double y2, Brush stroke, double thickness)
    {
        c.Children.Add(new Line
        {
            X1 = x1,
            Y1 = y1,
            X2 = x2,
            Y2 = y2,
            Stroke = stroke,
            StrokeThickness = thickness
        });
    }

    private static void AddText(Canvas c, string text, double x, double y, double size, Brush color, FontWeight? weight = null)
    {
        var tb = new TextBlock
        {
            Text = text,
            FontSize = size,
            Foreground = color,
            FontWeight = weight ?? FontWeights.Normal
        };
        Canvas.SetLeft(tb, x);
        Canvas.SetTop(tb, y);
        c.Children.Add(tb);
    }
}
