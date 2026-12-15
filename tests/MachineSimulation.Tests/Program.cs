using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using MachineSimulation.ControlLibrary;
using MachineSimulation.Core;
using Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi;

int passed = 0;
int failed = 0;

void Assert(bool condition, string name)
{
    if (condition)
    {
        passed++;
        Console.WriteLine($"[PASS] {name}");
    }
    else
    {
        failed++;
        Console.WriteLine($"[FAIL] {name}");
    }
}

// 1. Vitme Single Axis: Move_Jog_Plus(200) & sensors
{
    var engine = new SimulationEngine();
    engine.SelectMachine(MachineType.VitmeSingleAxis);

    var moveBeforeServo = engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveJogPlus, Axis = 0, Value1 = 200 });
    Assert(!moveBeforeServo.Success, "Vitme rejects MoveJogPlus when Servo is OFF");

    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ServoOn, Axis = 0 }).Success, "Vitme ServoOn succeeds");
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveJogPlus, Axis = 0, Value1 = 200, Value2 = 100 }).Success, "Vitme MoveJogPlus(200) accepted");

    for (int i = 0; i < 60; i++) engine.Step(0.05); // 3.0s at 100mm/s -> 200mm

    var pos = engine.ProcessRequest(new MotionRequest { Command = MotionCommand.GetPos, Axis = 0 }).NumericValue;
    var di4 = engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 4 }).BoolValue;
    Assert(Math.Abs(pos - 200.0) < 0.1, $"Vitme reached 200.0mm (actual: {pos:F2})");
    Assert(di4, "Vitme POS_200MM sensor (DI 4) is ON at 200mm");

    // E-Stop test
    engine.ToggleEStop(true);
    var moveWhileEStop = engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 0, Value1 = 50 });
    Assert(!moveWhileEStop.Success, "Vitme rejects MoveAbs during E-Stop");
}

// 2. Pick & Place: Full pick and place cycle
{
    var engine = new SimulationEngine();
    engine.SelectMachine(MachineType.PickAndPlace);
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ServoOn, Axis = 0 });
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ServoOn, Axis = 1 });

    // Move to Pick (60, 120)
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 0, Value1 = 60, Value2 = 200 });
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 1, Value1 = 120, Value2 = 200 });
    for (int i = 0; i < 40; i++) engine.Step(0.05);

    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = 0, BitValue = true });
    engine.Step(0.05);
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 3 }).BoolValue, "Pick&Place VACUUM_OK (DI 3) turns ON when part picked");

    // Lift Z, move X to 320, lower Z, release vacuum
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 1, Value1 = 0, Value2 = 200 });
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 0, Value1 = 320, Value2 = 200 });
    for (int i = 0; i < 40; i++) engine.Step(0.05);

    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.MoveAbs, Axis = 1, Value1 = 120, Value2 = 200 });
    for (int i = 0; i < 20; i++) engine.Step(0.05);

    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = 0, BitValue = false });
    engine.Step(0.05);

    var snap = engine.GetSnapshot();
    Assert(snap.GoodCount == 1, $"Pick&Place GoodCount == 1 after placing (actual: {snap.GoodCount})");
}

// 3. Conveyor Sorter: Belt movement & pusher cylinder
{
    var engine = new SimulationEngine();
    engine.SelectMachine(MachineType.ConveyorSorter);
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = 0, BitValue = true });
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = 1, BitValue = true });

    for (int i = 0; i < 20; i++) engine.Step(0.05);

    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 4 }).BoolValue, "Conveyor PUSHER_EXTENDED (DI 4) turns ON");
    engine.ProcessRequest(new MotionRequest { Command = MotionCommand.WriteDO, Channel = 1, BitValue = false });
    for (int i = 0; i < 20; i++) engine.Step(0.05);
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 3 }).BoolValue, "Conveyor PUSHER_RETRACTED (DI 3) turns ON");
}

// 4. Molding Inspection: Parallel Y1/Y2 stages + Vision X scan + SPEC check
{
    var engine = new SimulationEngine();
    engine.SelectMachine(MachineType.MoldingInspection);
    var molding = (MoldingInspectionScenario)engine.ActiveScenario;

    // Press BTN 1 + BTN 2 simultaneously -> Stage 1 (Y1) moves into chamber
    molding.PressButtonsCombo(true, true, false);
    for (int i = 0; i < 30; i++) engine.Step(0.05); // 1.5s
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 4 }).BoolValue,
        "Molding Y1_IN_POS (DI 4) turns ON after pressing BTN 1+2");
    Assert(molding.IsVisionScanning, "Molding Vision starts scanning Stage 1");

    // While Vision is busy scanning Stage 1, press BTN 2 + BTN 3 -> Stage 2 (Y2) enters in parallel
    molding.PressButtonsCombo(false, true, true);
    for (int i = 0; i < 30; i++) engine.Step(0.05); // 1.5s
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 6 }).BoolValue,
        "Molding Y2_IN_POS (DI 6) enters in parallel while Stage 1/Vision runs");

    // Step until all 4 JIGs finish and both stages return to load position
    for (int i = 0; i < 300; i++) engine.Step(0.05);

    var snap = engine.GetSnapshot();
    Assert(snap.GoodCount + snap.NgCount == 4, $"Molding inspected all 4 JIGs (total={snap.GoodCount + snap.NgCount})");
    Assert(snap.NgCount >= 1, $"Molding detected at least 1 NG sample out of 4 JIGs (NG={snap.NgCount})");
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 3 }).BoolValue,
        "Molding Stage 1 returned to Y1_OUT_POS (DI 3)");
    Assert(engine.ProcessRequest(new MotionRequest { Command = MotionCommand.ReadDI, Channel = 5 }).BoolValue,
        "Molding Stage 2 returned to Y2_OUT_POS (DI 5)");
}

// 5. Molding Auto Line: Input conveyor pairs + Robot load/unload + parallel Y1/Y2 + Vision + Output conveyor
{
    var engine = new SimulationEngine();
    engine.SelectMachine(MachineType.MoldingAutoLine);
    var autoLine = (MoldingAutoLineScenario)engine.ActiveScenario;

    // Run simulation for ~10s: Input conveyor delivers pair, Robot loads Stage 1, Stage 1 enters chamber,
    // Robot loads Stage 2 in parallel, Vision inspects, and inspected pair reaches Output conveyor
    bool sawRobotHolding = false;
    bool sawStage1In = false;
    bool sawOutputPair = false;
    for (int i = 0; i < 360; i++)
    {
        engine.Step(0.05);
        if (autoLine.RobotHeldPair != null) sawRobotHolding = true;
        if (autoLine.DigitalInputs[3].Value) sawStage1In = true;
        if (autoLine.OutputPairs.Count > 0) sawOutputPair = true;
    }

    var snap = engine.GetSnapshot();
    Assert(sawRobotHolding, "AutoLine Robot picked up a panel pair");
    Assert(sawStage1In, "AutoLine Stage 1 entered inspection chamber (Y1_IN_POS)");
    Assert(snap.GoodCount + snap.NgCount >= 4, $"AutoLine Vision inspected >= 4 panels (total={snap.GoodCount + snap.NgCount})");
    Assert(sawOutputPair, "AutoLine Robot unloaded inspected pair onto Output Conveyor");
}

// 6. MachineSimulation.ControlLibrary end-to-end IPC test (Bài 1 APIs)
{
    var engine = new SimulationEngine();
    string testPipe = $"MachineSimTest_{Guid.NewGuid():N}";
    using var cts = new CancellationTokenSource();

    var simLoopTask = Task.Run(async () =>
    {
        while (!cts.Token.IsCancellationRequested)
        {
            engine.Step(0.025);
            await Task.Delay(25, cts.Token).ConfigureAwait(false);
        }
    });

    var serverTask = Task.Run(async () =>
    {
        using var pipe = new NamedPipeServerStream(
            testPipe, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
        await pipe.WaitForConnectionAsync(cts.Token).ConfigureAwait(false);
        var utf8NoBom = new UTF8Encoding(false);
        using var reader = new StreamReader(pipe, utf8NoBom, false, leaveOpen: true);
        using var writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true) { AutoFlush = true };
        while (!cts.Token.IsCancellationRequested && pipe.IsConnected)
        {
            string? line = await reader.ReadLineAsync(cts.Token).ConfigureAwait(false);
            if (line is null) break;
            var req = JsonSerializer.Deserialize<MotionRequest>(line)!;
            var res = engine.ProcessRequest(req);
            await writer.WriteLineAsync(JsonSerializer.Serialize(res)).ConfigureAwait(false);
        }
    });

    using var ctrl = new MachineController(testPipe);
    Assert(ctrl.Connect(3000), "ControlLibrary Connect() succeeds");
    Assert(ctrl.Select_Machine(SimulatedMachine.VitmeSingleAxis), "ControlLibrary Select_Machine(VitmeSingleAxis) succeeds");
    Assert(ctrl.Reset_Machine(), "ControlLibrary Reset_Machine() succeeds");
    Assert(ctrl.Servo_On(), "ControlLibrary Servo_On() succeeds");
    Assert(ctrl.Home_Machine() && ctrl.Wait_Move_Done(), "ControlLibrary Home_Machine() succeeds");

    // Distance JOG_PLUS / JOG_MINUS
    Assert(ctrl.JOG_PLUS(120.0, 200.0) && ctrl.Wait_Move_Done(), "ControlLibrary JOG_PLUS(120mm) completes");
    Assert(Math.Abs(ctrl.Get_Pos() - 120.0) < 1.0, $"ControlLibrary pos is ~120mm (actual: {ctrl.Get_Pos():F1})");
    Assert(ctrl.JOG_MINUS(40.0, 200.0) && ctrl.Wait_Move_Done(), "ControlLibrary JOG_MINUS(40mm) completes");
    Assert(Math.Abs(ctrl.Get_Pos() - 80.0) < 1.0, $"ControlLibrary pos is ~80mm (actual: {ctrl.Get_Pos():F1})");

    // Hold-to-Jog JOG_PLUS(true/false) & JOG_MINUS(true/false)
    double posBeforeHoldPlus = ctrl.Get_Pos();
    Assert(ctrl.JOG_PLUS(true, 150.0), "ControlLibrary JOG_PLUS(true) starts continuous jog");
    Thread.Sleep(350);
    Assert(ctrl.JOG_PLUS(false), "ControlLibrary JOG_PLUS(false) stops jog");
    double posAfterHoldPlus = ctrl.Get_Pos();
    Assert(posAfterHoldPlus > posBeforeHoldPlus + 10.0 && posAfterHoldPlus < 300.0,
        $"ControlLibrary JOG_PLUS(hold) moved and stopped mid-stroke (from {posBeforeHoldPlus:F1} to {posAfterHoldPlus:F1})");

    Assert(ctrl.JOG_MINUS(true, 150.0), "ControlLibrary JOG_MINUS(true) starts continuous jog");
    Thread.Sleep(250);
    Assert(ctrl.JOG_MINUS(false), "ControlLibrary JOG_MINUS(false) stops jog");
    double posAfterHoldMinus = ctrl.Get_Pos();
    Assert(posAfterHoldMinus < posAfterHoldPlus - 10.0,
        $"ControlLibrary JOG_MINUS(hold) moved negative and stopped (from {posAfterHoldPlus:F1} to {posAfterHoldMinus:F1})");

    Assert(ctrl.Servo_Off() && ctrl.Servo(true) && ctrl.Servo(false), "ControlLibrary Servo_Off / Servo(bool) work");

    cts.Cancel();
    try { Task.WaitAll([simLoopTask, serverTask], 500); } catch { }
}

// Helper for end-to-end Named Pipe controller tests
void RunWithPipeServer(Action<string, SimulationEngine> runTest)
{
    var engine = new SimulationEngine();
    string testPipe = $"MachineSimTest_{Guid.NewGuid():N}";
    using var cts = new CancellationTokenSource();

    var simLoopTask = Task.Run(async () =>
    {
        while (!cts.Token.IsCancellationRequested)
        {
            engine.Step(0.025);
            await Task.Delay(25, cts.Token).ConfigureAwait(false);
        }
    });

    var serverTask = Task.Run(async () =>
    {
        using var pipe = new NamedPipeServerStream(
            testPipe, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
        await pipe.WaitForConnectionAsync(cts.Token).ConfigureAwait(false);
        var utf8NoBom = new UTF8Encoding(false);
        using var reader = new StreamReader(pipe, utf8NoBom, false, leaveOpen: true);
        using var writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true) { AutoFlush = true };
        while (!cts.Token.IsCancellationRequested && pipe.IsConnected)
        {
            string? line = await reader.ReadLineAsync(cts.Token).ConfigureAwait(false);
            if (line is null) break;
            var req = JsonSerializer.Deserialize<MotionRequest>(line)!;
            var res = engine.ProcessRequest(req);
            await writer.WriteLineAsync(JsonSerializer.Serialize(res)).ConfigureAwait(false);
        }
    });

    try
    {
        runTest(testPipe, engine);
    }
    finally
    {
        cts.Cancel();
        try { Task.WaitAll([simLoopTask, serverTask], 500); } catch { }
    }
}

// 7. VitmeController (Bài 1)
RunWithPipeServer((pipeName, _) =>
{
    using var vitme = new VitmeController(pipeName);
    Assert(vitme.Connect() && vitme.Servo_On() && vitme.Home_Machine() && vitme.Wait_Move_Done(),
        "VitmeController Connect + Servo_On + Home_Machine");
    Assert(vitme.JOG_PLUS(100, 250) && vitme.Wait_Move_Done() && vitme.Is_At_100mm,
        "VitmeController JOG_PLUS(100) triggers Is_At_100mm");
});

// 8. PickAndPlaceController (Bài 2)
RunWithPipeServer((pipeName, engine) =>
{
    using var pnp = new PickAndPlaceController(pipeName);
    Assert(pnp.Connect() && pnp.Servo_On_All() && pnp.Home_All() && pnp.Wait_All_Done(),
        "PickAndPlaceController Connect + Servo_On_All + Home_All");
    Assert(pnp.Wait_Part_At_Pick() && pnp.Pick_Part(speedX: 280, speedZ: 220),
        "PickAndPlaceController Pick_Part succeeds");
    Assert(pnp.Is_Vacuum_Ok, "PickAndPlaceController Is_Vacuum_Ok is ON");
    Assert(pnp.Place_Part(speedX: 280, speedZ: 220), "PickAndPlaceController Place_Part succeeds");
    Assert(engine.GetSnapshot().GoodCount == 1, "PickAndPlaceController GoodCount == 1");
});

// 9. ConveyorSorterController (Bài 3)
RunWithPipeServer((pipeName, _) =>
{
    using var conv = new ConveyorSorterController(pipeName);
    Assert(conv.Connect() && conv.Conveyor_Start(), "ConveyorSorterController Connect + Conveyor_Start");
    Assert(conv.Push_And_Retract(), "ConveyorSorterController Push_And_Retract completes");
    Assert(conv.Is_Pusher_Retracted, "ConveyorSorterController Is_Pusher_Retracted is ON");
});

// 10. MoldingInspectionController (Bài 4 - 2 parallel threads)
RunWithPipeServer((pipeName, engine) =>
{
    using var molding = new MoldingInspectionController(pipeName);
    Assert(molding.Connect() && molding.Set_Auto_Mode(false) && molding.Servo_On_All(),
        "MoldingInspectionController Connect + manual SDK mode + Servo_On_All");

    var t1 = Task.Run(() =>
    {
        molding.Stage1_Move_In(260);
        molding.Wait_Stage1_Done();
        molding.Scan_Jig_Edges_And_Measure(1, scanSpeed: 280, settleMs: 280);
        molding.Scan_Jig_Edges_And_Measure(2, scanSpeed: 280, settleMs: 280);
        molding.Stage1_Move_Out(260);
        molding.Wait_Stage1_Done();
    });
    var t2 = Task.Run(() =>
    {
        molding.Stage2_Move_In(260);
        molding.Wait_Stage2_Done();
        molding.Scan_Jig_Edges_And_Measure(3, scanSpeed: 280, settleMs: 280);
        molding.Scan_Jig_Edges_And_Measure(4, scanSpeed: 280, settleMs: 280);
        molding.Stage2_Move_Out(260);
        molding.Wait_Stage2_Done();
    });
    Task.WaitAll(t1, t2);

    var snap = engine.GetSnapshot();
    Assert(snap.GoodCount + snap.NgCount == 4, $"MoldingInspectionController inspected 4 JIGs (total={snap.GoodCount + snap.NgCount})");
    Assert(molding.Is_Stage1_At_Out && molding.Is_Stage2_At_Out, "MoldingInspectionController both stages returned");
});

// 11. MoldingAutoLineController (Bài 5 - Input Conveyor + Robot + Stage + Vision + Output Conveyor)
RunWithPipeServer((pipeName, engine) =>
{
    using var line = new MoldingAutoLineController(pipeName);
    Assert(line.Connect() && line.Set_Auto_Line(false) && line.Servo_On_All(),
        "MoldingAutoLineController Connect + manual SDK mode + Servo_On_All");
    Assert(line.In_Conveyor_Start() && line.Out_Conveyor_Start(),
        "MoldingAutoLineController conveyors started");
    Assert(line.Wait_Input_Pair_Ready(5000), "MoldingAutoLineController input pair arrived at pick");
    Assert(line.Robot_Load_Stage_From_Input(1, gripDelayMs: 60),
        "MoldingAutoLineController Robot_Load_Stage_From_Input(1) succeeds");
    Assert(line.Has_Jig_Panel(1) && line.Has_Jig_Panel(2),
        "MoldingAutoLineController JIG #1 & #2 populated");
    Assert(line.Stage1_Move_In(260) && line.Wait_Stage1_Done(),
        "MoldingAutoLineController Stage1_Move_In succeeds");
    line.Scan_Jig_Edges_And_Measure(1, scanSpeed: 280, settleMs: 280);
    line.Scan_Jig_Edges_And_Measure(2, scanSpeed: 280, settleMs: 280);
    Assert(line.Stage1_Move_Out(260) && line.Wait_Stage1_Done(),
        "MoldingAutoLineController Stage1_Move_Out succeeds");
    Assert(line.Robot_Unload_Stage_To_Output(1, gripDelayMs: 60),
        "MoldingAutoLineController Robot_Unload_Stage_To_Output(1) succeeds");
    var snap = engine.GetSnapshot();
    Assert(snap.GoodCount + snap.NgCount == 2, $"MoldingAutoLineController inspected 2 panels on Stage 1 (total={snap.GoodCount + snap.NgCount})");
});

// 12. Inovance EtherCAT ImcApi Vendor Shim tests
RunWithPipeServer((pipeName, engine) =>
{
    ImcSimConfig.PipeName = pipeName;
    try
    {
        int cardsNum = 0;
        Assert(ImcApi.IMC_GetCardsNum(ref cardsNum) == ImcApi.EXE_SUCCESS && cardsNum == 1,
            $"IMC_GetCardsNum returns EXE_SUCCESS and cardsNum={cardsNum}");

        ulong handle = 0;
        Assert(ImcApi.IMC_OpenCard(0, ref handle, 1) == ImcApi.EXE_SUCCESS && handle != 0,
            $"IMC_OpenCard returns valid handle={handle}");

        try
        {
            uint masterSts = 0;
            Assert(ImcApi.IMC_GetECATMasterSts(handle, ref masterSts) == ImcApi.EXE_SUCCESS && masterSts == ImcApi.EC_MASTER_OP,
                $"IMC_GetECATMasterSts returns EC_MASTER_OP ({masterSts})");

            ImcApi.TRsouresNum res = default;
            Assert(ImcApi.IMC_GetCardResource(handle, ref res) == ImcApi.EXE_SUCCESS && res.axNum >= 1,
                $"IMC_GetCardResource reports axes={res.axNum}");

            ImcSimConfig.SelectMachine(handle, SimulatedMachine.VitmeSingleAxis);

            Assert(ImcApi.IMC_AxServoOn(handle, 0, 1) == ImcApi.EXE_SUCCESS, "IMC_AxServoOn(0) succeeds");

            int[] sts = new int[1];
            Assert(ImcApi.IMC_GetAxSts(handle, 0, sts, 1) == ImcApi.EXE_SUCCESS &&
                   (((uint)sts[0] & ImcApi.AX_SVON_BIT) != 0),
                "IMC_GetAxSts sets AX_SVON_BIT after ServoOn");

            Assert(ImcApi.IMC_StartEcatAxCSPHoming(handle, 0, 17, 1, 1, 60.0, 20.0, 300.0, 0.0) == ImcApi.EXE_SUCCESS,
                "IMC_StartEcatAxCSPHoming(0) succeeds");

            short homeSts = 0;
            for (int i = 0; i < 60; i++)
            {
                ImcApi.IMC_GetHomingStatus(handle, 0, ref homeSts);
                if (homeSts == ImcApi.HOME_SUCESS) break;
                Thread.Sleep(30);
            }
            Assert(homeSts == ImcApi.HOME_SUCESS, $"IMC_GetHomingStatus reached HOME_SUCESS ({homeSts})");

            Assert(ImcApi.IMC_SetSingleAxMvPara(handle, 0, 120.0, 500.0, 500.0) == ImcApi.EXE_SUCCESS,
                "IMC_SetSingleAxMvPara succeeds");
            Assert(ImcApi.IMC_StartPtpMove(handle, 0, 150.0, 0) == ImcApi.EXE_SUCCESS,
                "IMC_StartPtpMove(0 -> 150.0 mm) succeeds");

            for (int i = 0; i < 80; i++)
            {
                ImcApi.IMC_GetAxSts(handle, 0, sts, 1);
                if (((uint)sts[0] & ImcApi.AX_BUSY_BIT) == 0) break;
                Thread.Sleep(30);
            }

            double[] enc = new double[1];
            Assert(ImcApi.IMC_GetAxEncPos(handle, 0, enc, 1) == ImcApi.EXE_SUCCESS && Math.Abs(enc[0] - 150.0) < 0.5,
                $"IMC_GetAxEncPos reached {enc[0]:F2} mm");

            // Test unit conversion with IMC_SetAxEquiv (1000 pulses/mm)
            Assert(ImcApi.IMC_SetAxEquiv(handle, 0, new[] { 1000.0 }, 1) == ImcApi.EXE_SUCCESS, "IMC_SetAxEquiv(1000) succeeds");
            Assert(ImcApi.IMC_SetSingleAxMvPara(handle, 0, 120.0, 500.0, 500.0) == ImcApi.EXE_SUCCESS,
                "IMC_SetSingleAxMvPara(120 pulse/ms) succeeds");
            Assert(ImcApi.IMC_StartPtpMove(handle, 0, 200000.0, 0) == ImcApi.EXE_SUCCESS,
                "IMC_StartPtpMove(200000 pulses = 200 mm) succeeds");

            for (int i = 0; i < 80; i++)
            {
                ImcApi.IMC_GetAxSts(handle, 0, sts, 1);
                if (((uint)sts[0] & ImcApi.AX_BUSY_BIT) == 0) break;
                Thread.Sleep(30);
            }
            Assert(ImcApi.IMC_GetAxEncPos(handle, 0, enc, 1) == ImcApi.EXE_SUCCESS && Math.Abs(enc[0] - 200000.0) < 500.0,
                $"IMC_GetAxEncPos in pulses reached {enc[0]:F0}");
            ImcApi.IMC_SetAxEquiv(handle, 0, new[] { 1.0 }, 1);

            // Jog start & stop
            Assert(ImcApi.IMC_StartJogMove(handle, 0, -60.0) == ImcApi.EXE_SUCCESS, "IMC_StartJogMove(-60) succeeds");
            Thread.Sleep(150);
            Assert(ImcApi.IMC_AxMoveStop(handle, 0, 0) == ImcApi.EXE_SUCCESS, "IMC_AxMoveStop succeeds");

            // Ecat DO / DI
            Assert(ImcApi.IMC_SetEcatDoBit(handle, 0, 1) == ImcApi.EXE_SUCCESS, "IMC_SetEcatDoBit(0, 1) succeeds");
            short doVal = 0;
            Assert(ImcApi.IMC_GetEcatDoBit(handle, 0, ref doVal) == ImcApi.EXE_SUCCESS && doVal == 1, $"IMC_GetEcatDoBit(0) reads back {doVal}");
            short diVal = 0;
            Assert(ImcApi.IMC_GetEcatDiBit(handle, 2, ref diVal) == ImcApi.EXE_SUCCESS, "IMC_GetEcatDiBit(2) succeeds");
            Assert(ImcApi.IMC_SetEcatDoBit(handle, 0, 0) == ImcApi.EXE_SUCCESS, "IMC_SetEcatDoBit(0, 0) succeeds");

            Assert(ImcApi.IMC_AxServoOff(handle, 0, 1) == ImcApi.EXE_SUCCESS, "IMC_AxServoOff(0) succeeds");
        }
        finally
        {
            Assert(ImcApi.IMC_CloseCard(handle) == ImcApi.EXE_SUCCESS, "IMC_CloseCard succeeds");
        }
    }
    finally
    {
        ImcSimConfig.PipeName = "MachineSimulationPipe";
    }
});

Console.WriteLine($"\nSummary: {passed} passed, {failed} failed.");
return failed == 0 ? 0 : 1;
