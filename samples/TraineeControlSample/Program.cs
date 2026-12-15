using MachineSimulation.Core;
using MachineSimulation.SDK;

Console.WriteLine("=== Trainee PC-Control Sample ===");
Console.WriteLine("Đảm bảo ứng dụng MachineSimulation.App đang chạy trước khi nhấn Enter...");

using var card = new MotionCard();
if (!card.Connect(3000))
{
    Console.WriteLine($"Không thể kết nối: {card.LastErrorMessage}");
    return;
}

Console.WriteLine("Đã kết nối tới MachineSimulation!");
Console.WriteLine("Chọn chế độ chạy thử:");
Console.WriteLine("  1 - Bài 1: Trục Vitme Đơn (Move_Jog_Plus(200))");
Console.WriteLine("  2 - Bài 2: Gắp & Đặt (Pick & Place)");
Console.WriteLine("  3 - Bài 3: Băng Tải Phân Loại (Conveyor Sorter)");
Console.WriteLine("  4 - Bài 4: Molding Inspection (2 Giá đỡ Y1/Y2 song song + Vision X)");
Console.WriteLine("  5 - Bài 5: Molding Auto Line (Băng tải cặp Panel + Tay Robot + Vision)");
Console.WriteLine("  6 - Demo Inovance ImcApi (Bài 1 - Vitme bằng hàm IMC_* của Inovance)");
Console.Write("Nhập lựa chọn (1/2/3/4/5/6): ");
string? choice = Console.ReadLine()?.Trim();

switch (choice)
{
    case "1":
        RunVitmeDemo(card);
        break;
    case "2":
        RunPickAndPlaceDemo(card);
        break;
    case "3":
        RunConveyorDemo(card);
        break;
    case "4":
        RunMoldingInspectionDemo(card);
        break;
    case "5":
        RunMoldingAutoLineDemo(card);
        break;
    case "6":
        RunInovanceVitmeDemo();
        break;
    default:
        RunVitmeDemo(card);
        break;
}

static void RunVitmeDemo(MotionCard card)
{
    card.Select_Machine(MachineType.VitmeSingleAxis);
    card.Reset_Machine();
    card.Servo_On(0);
    card.Home(0);
    card.Wait_Move_Done(0);

    Console.WriteLine("Gọi Move_Jog_Plus(200)...");
    card.Write_DO(0, true); // Bật đèn RUN
    card.Move_Jog_Plus(200);
    card.Wait_Move_Done(0);

    Console.WriteLine($"Vị trí hiện tại: {card.Get_Pos(0):F1} mm | Cảm biến POS_200MM (DI 4): {card.Read_DI(4)}");
    Thread.Sleep(1000);

    Console.WriteLine("Quay về 100mm bằng Move_Abs(0, 100, 120)...");
    card.Move_Abs(0, 100, 120);
    card.Wait_Move_Done(0);
    Console.WriteLine($"Vị trí hiện tại: {card.Get_Pos(0):F1} mm | Cảm biến POS_100MM (DI 3): {card.Read_DI(3)}");
    card.Write_DO(0, false);
}

static void RunPickAndPlaceDemo(MotionCard card)
{
    card.Select_Machine(MachineType.PickAndPlace);
    card.Reset_Machine();
    card.Servo_On(0);
    card.Servo_On(1);
    card.Home(0);
    card.Home(1);
    card.Wait_Move_Done(0);
    card.Wait_Move_Done(1);

    for (int cycle = 1; cycle <= 3; cycle++)
    {
        Console.WriteLine($"--- Chu kỳ {cycle} ---");
        while (!card.Read_DI(2)) Thread.Sleep(50); // Chờ PART_AT_PICK (DI 2)

        card.Move_Abs(0, 60, 160);
        card.Wait_Move_Done(0);

        card.Move_Abs(1, 120, 120);
        card.Wait_Move_Done(1);

        card.Write_DO(0, true); // VACUUM_ON
        Thread.Sleep(150);

        card.Move_Abs(1, 0, 120);
        card.Wait_Move_Done(1);

        card.Move_Abs(0, 320, 160);
        card.Wait_Move_Done(0);

        card.Move_Abs(1, 120, 120);
        card.Wait_Move_Done(1);

        card.Write_DO(0, false); // Nhả phôi
        Thread.Sleep(150);

        card.Move_Abs(1, 0, 120);
        card.Wait_Move_Done(1);
    }
}

static void RunConveyorDemo(MotionCard card)
{
    card.Select_Machine(MachineType.ConveyorSorter);
    card.Reset_Machine();
    card.Write_DO(0, true); // Bật băng tải (CONVEYOR_RUN)

    Console.WriteLine("Đang chạy băng tải phân loại trong 15 giây...");
    var start = Environment.TickCount64;
    while (Environment.TickCount64 - start < 15000)
    {
        bool atSort = card.Read_DI(1); // SENSOR_SORT_ZONE
        bool isNg = card.Read_DI(2);   // SENSOR_IS_NG
        if (atSort && isNg)
        {
            Console.WriteLine("Phát hiện phôi NG! Kích hoạt xi lanh đẩy...");
            card.Write_DO(1, true); // PUSHER_EXTEND
            while (!card.Read_DI(4)) Thread.Sleep(20); // Chờ PUSHER_EXTENDED
            card.Write_DO(1, false); // Thu xi lanh
            while (!card.Read_DI(3)) Thread.Sleep(20); // Chờ PUSHER_RETRACTED
        }
        Thread.Sleep(25);
    }
    card.Write_DO(0, false);
}

static void RunMoldingInspectionDemo(MotionCard card)
{
    card.Select_Machine(MachineType.MoldingInspection);
    card.Reset_Machine();
    card.Write_DO(3, false); // Tắt Auto nội bộ để chương trình C# tự điều khiển toàn bộ trục & Vision
    card.Write_DO(1, true);  // LAMP_RUN ON

    card.Servo_On(0); // X - Camera Vision
    card.Servo_On(1); // Y1 - Giá đỡ 1
    card.Servo_On(2); // Y2 - Giá đỡ 2
    card.Home(0, 200);
    card.Home(1, 160);
    card.Home(2, 160);
    card.Wait_Move_Done(0);
    card.Wait_Move_Done(1);
    card.Wait_Move_Done(2);

    using var visionLock = new SemaphoreSlim(1, 1);

    async Task RunStageAsync(int stageAxis, int[] jigIndices)
    {
        Console.WriteLine($"[Luồng Y{stageAxis}] Đưa giá đỡ {stageAxis} vào buồng kiểm tra...");
        card.Move_Abs(stageAxis, MoldingInspectionScenario.InspectEntryY, 170);
        card.Wait_Move_Done(stageAxis);

        await visionLock.WaitAsync();
        try
        {
            foreach (int jigIdx in jigIndices)
            {
                double jx = MoldingInspectionScenario.JigXCenters[jigIdx];
                double leftX = jx - MoldingInspectionScenario.PanelHalfW;
                double rightX = jx + MoldingInspectionScenario.PanelHalfW;
                double entryY = MoldingInspectionScenario.InspectEntryY;
                double farY = MoldingInspectionScenario.InspectFarY;

                Console.WriteLine($"[Vision] Quét JIG #{jigIdx + 1} (X={jx}mm)...");
                card.Move_Abs(0, leftX, 260);
                card.Move_Abs(stageAxis, entryY, 150);
                card.Wait_Move_Done(0);
                card.Wait_Move_Done(stageAxis);

                // Quét 4 cạnh (X ngang, Y1/Y2 dọc)
                card.Move_Abs(0, rightX, 110);
                card.Wait_Move_Done(0);
                card.Move_Abs(stageAxis, farY, 110);
                card.Wait_Move_Done(stageAxis);
                card.Move_Abs(0, leftX, 110);
                card.Wait_Move_Done(0);
                card.Move_Abs(stageAxis, entryY, 110);
                card.Wait_Move_Done(stageAxis);

                // Trigger đo & so sánh SPEC
                card.Write_DO(0, true);
                Thread.Sleep(350);
                card.Write_DO(0, false);
                bool ok = card.Read_DI(13);
                Console.WriteLine($"[Vision] Kết quả JIG #{jigIdx + 1}: {(ok ? "OK" : "NG")}");
            }
        }
        finally
        {
            visionLock.Release();
        }

        Console.WriteLine($"[Luồng Y{stageAxis}] Trả giá đỡ {stageAxis} ra vị trí nhận/trả hàng...");
        card.Move_Abs(stageAxis, MoldingInspectionScenario.LoadPosY, 170);
        card.Wait_Move_Done(stageAxis);
    }

    // Chạy 2 luồng song song: Giá đỡ 1 (JIG #1, #2) và Giá đỡ 2 (JIG #3, #4)
    var t1 = Task.Run(() => RunStageAsync(1, [0, 1]));
    Thread.Sleep(400); // Giả lập người công nhân bấm BTN 2+3 ngay sau BTN 1+2
    var t2 = Task.Run(() => RunStageAsync(2, [2, 3]));
    Task.WaitAll(t1, t2);

    card.Write_DO(1, false);
    Console.WriteLine("Hoàn tất chu kỳ Molding Inspection cho cả 4 JIG!");
}

static void RunMoldingAutoLineDemo(MotionCard card)
{
    card.Select_Machine(MachineType.MoldingAutoLine);
    card.Reset_Machine();
    card.Write_DO(3, false); // Tắt Auto Line nội bộ để C# SDK tự điều phối Robot, Băng tải, Y1/Y2 & Vision
    card.Write_DO(1, true);  // Bật băng tải cấp cặp panel
    card.Write_DO(2, true);  // Bật băng tải nhận cặp panel

    for (int ax = 0; ax < 5; ax++) card.Servo_On(ax);

    void RobotMove(double rx, double ry)
    {
        card.Move_Abs(3, rx, 260);
        card.Move_Abs(4, ry, 180);
        card.Wait_Move_Done(3);
        card.Wait_Move_Done(4);
    }

    for (int stage = 1; stage <= 2; stage++)
    {
        Console.WriteLine($"[AutoLine SDK] Chờ cặp panel sẵn sàng tại băng tải cấp (DI 1)...");
        while (!card.Read_DI(1)) Thread.Sleep(40);

        double stageX = stage == 1 ? 150.0 : 450.0;
        Console.WriteLine($"[Robot] Gắp cặp panel từ băng tải cấp -> đặt vào Giá đỡ {stage}...");
        RobotMove(MoldingAutoLineScenario.InConvPickX, MoldingAutoLineScenario.ConveyorY);
        card.Write_DO(0, true); // Kẹp cặp panel
        Thread.Sleep(150);

        RobotMove(stageX, MoldingAutoLineScenario.LoadPosY);
        card.Write_DO(0, false); // Nhả vào 2 JIG trên giá đỡ
        Thread.Sleep(150);
        RobotMove(MoldingAutoLineScenario.RobotParkX, MoldingAutoLineScenario.RobotParkY);

        Console.WriteLine($"[Stage {stage}] Đưa Giá đỡ {stage} vào buồng kiểm tra...");
        card.Move_Abs(stage, MoldingAutoLineScenario.InspectEntryY, 180);
        card.Wait_Move_Done(stage);

        int firstJig = stage == 1 ? 0 : 2;
        for (int j = firstJig; j < firstJig + 2; j++)
        {
            double jx = MoldingAutoLineScenario.JigXCenters[j];
            card.Move_Abs(0, jx - MoldingAutoLineScenario.PanelHalfW, 260);
            card.Move_Abs(stage, MoldingAutoLineScenario.InspectEntryY, 160);
            card.Wait_Move_Done(0);
            card.Wait_Move_Done(stage);

            card.Move_Abs(0, jx + MoldingAutoLineScenario.PanelHalfW, 120);
            card.Wait_Move_Done(0);
            card.Move_Abs(stage, MoldingAutoLineScenario.InspectFarY, 120);
            card.Wait_Move_Done(stage);

            card.Write_DO(5, true); // VISION_TRIGGER
            Thread.Sleep(320);
            card.Write_DO(5, false);
            Console.WriteLine($"[Vision] JIG #{j + 1}: {(card.Read_DI(13) ? "OK" : "NG")}");
        }

        Console.WriteLine($"[Stage {stage}] Trả Giá đỡ {stage} ra ngoài -> Robot chuyển sang băng tải nhận...");
        card.Move_Abs(stage, MoldingAutoLineScenario.LoadPosY, 180);
        card.Wait_Move_Done(stage);

        RobotMove(stageX, MoldingAutoLineScenario.LoadPosY);
        card.Write_DO(0, true);
        Thread.Sleep(150);
        RobotMove(MoldingAutoLineScenario.OutConvPlaceX, MoldingAutoLineScenario.ConveyorY);
        card.Write_DO(0, false);
        Thread.Sleep(150);
        RobotMove(MoldingAutoLineScenario.RobotParkX, MoldingAutoLineScenario.RobotParkY);
    }

    Console.WriteLine("Hoàn tất chu kỳ Molding Auto Line (Bài 5)!");
}

static void RunInovanceVitmeDemo()
{
    Console.WriteLine("\n--- Demo Inovance EtherCAT ImcApi (Bài 1 - Trục Vitme) ---");

    int cardsNum = 0;
    uint ret = Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetCardsNum(ref cardsNum);
    Console.WriteLine($"IMC_GetCardsNum -> ret={ret}, cardsNum={cardsNum}");

    ulong cardHandle = 0;
    ret = Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_OpenCard(0, ref cardHandle, 1);
    if (ret != Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.EXE_SUCCESS)
    {
        Console.WriteLine($"IMC_OpenCard thất bại: 0x{ret:X}");
        return;
    }

    try
    {
        // Đảm bảo mô phỏng chọn Bài 1 (Vitme 1 trục)
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcSimConfig.SelectMachine(
            cardHandle, MachineSimulation.ControlLibrary.SimulatedMachine.VitmeSingleAxis);

        uint masterSts = 0;
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetECATMasterSts(cardHandle, ref masterSts);
        Console.WriteLine($"EtherCAT Master Status = {masterSts} (6 = OP)");

        // Servo ON trục 0
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_AxServoOn(cardHandle, 0, 1);

        // Homing về 0
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_StartEcatAxCSPHoming(
            cardHandle, 0, 17, 1, 1, 60.0, 20.0, 300.0, 0.0);
        short homeSts = 0;
        for (int i = 0; i < 60; i++)
        {
            Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetHomingStatus(cardHandle, 0, ref homeSts);
            if (homeSts == Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.HOME_SUCESS) break;
            Thread.Sleep(50);
        }
        Console.WriteLine($"Homing status = {homeSts}");

        // Thiết lập vận tốc PTP (mm/s, mm/s^2 khi Equiv = 1) và chạy đến 180 mm
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_SetSingleAxMvPara(
            cardHandle, 0, 100.0, 500.0, 500.0);
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_StartPtpMove(
            cardHandle, 0, 180.0, 0);

        int[] sts = new int[1];
        double[] enc = new double[1];
        for (int i = 0; i < 80; i++)
        {
            Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetAxSts(cardHandle, 0, sts, 1);
            Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetAxEncPos(cardHandle, 0, enc, 1);
            if (((uint)sts[0] & Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.AX_BUSY_BIT) == 0 &&
                ((uint)sts[0] & Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.AX_ARRIVE_BIT) != 0)
            {
                break;
            }
            Thread.Sleep(50);
        }
        Console.WriteLine($"Vị trí hiện tại (IMC_GetAxEncPos) = {enc[0]:F2} mm");

        // Bật/đọc DO 0 và tắt Servo
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_SetEcatDoBit(cardHandle, 0, 1);
        short diVal = 0;
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_GetEcatDiBit(cardHandle, 0, ref diVal);
        Console.WriteLine($"DO0 set=1, DI0={diVal}");
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_SetEcatDoBit(cardHandle, 0, 0);
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_AxServoOff(cardHandle, 0, 1);
    }
    finally
    {
        Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_CloseCard(cardHandle);
        Console.WriteLine("Đã đóng card Inovance mô phỏng.");
    }
}
