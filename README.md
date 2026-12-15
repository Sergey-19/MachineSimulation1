# MachineSimulation

Phần mềm mô phỏng máy tự động hóa 2D (C# WPF, .NET 9.0) dành cho đào tạo kỹ sư mới lập trình ứng dụng Windows C# (PC Control) điều khiển máy tự động.

## Cấu trúc Solution
- `src/MachineSimulation.Core`: Engine mô phỏng động học trục Vitme, xi lanh khí nén, cảm biến DI/DO và giao thức IPC.
- `src/MachineSimulation.SDK`: Thư viện API (`MotionCard`) mô phỏng chuẩn API của các hãng card motion (Inovance, Panasonic...) giao tiếp qua Named Pipe (`MachineSimulationPipe`).
- `src/MachineSimulation.App`: Ứng dụng WPF 2D hiển thị 3 tab bài tập máy thực hành, bảng theo dõi DI/DO, nút test nhanh, E-STOP và API Call Log.
- `samples/TraineeControlSample`: Chương trình C# mẫu minh họa cách học viên kết nối và điều khiển cả 3 máy.
- `tests/MachineSimulation.Tests`: Bộ kiểm thử tự động cho động học, cảm biến và E-Stop.

## Chạy nhanh
```powershell
# 1. Chạy ứng dụng mô phỏng
dotnet run --project src/MachineSimulation.App/MachineSimulation.App.csproj

# 2. Chạy chương trình điều khiển mẫu ở terminal khác
dotnet run --project samples/TraineeControlSample/TraineeControlSample.csproj
```
