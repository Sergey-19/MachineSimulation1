using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using MachineSimulation.Core;

namespace MachineSimulation.App;

public sealed class PipeServerHost : IDisposable
{
    private readonly SimulationEngine _engine;
    private readonly CancellationTokenSource _cts = new();
    private Task? _listenTask;

    public event Action<int>? ClientCountChanged;
    private int _clientCount;

    public PipeServerHost(SimulationEngine engine)
    {
        _engine = engine;
    }

    public void Start()
    {
        _listenTask = Task.Run(() => AcceptLoopAsync(_cts.Token));
    }

    private async Task AcceptLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var pipe = new NamedPipeServerStream(
                    IpcConstants.PipeName,
                    PipeDirection.InOut,
                    NamedPipeServerStream.MaxAllowedServerInstances,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous);

                await pipe.WaitForConnectionAsync(ct).ConfigureAwait(false);
                _ = Task.Run(() => HandleClientAsync(pipe, ct), ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch
            {
                await Task.Delay(200, ct).ConfigureAwait(false);
            }
        }
    }

    private async Task HandleClientAsync(NamedPipeServerStream pipe, CancellationToken ct)
    {
        int count = Interlocked.Increment(ref _clientCount);
        ClientCountChanged?.Invoke(count);

        try
        {
            var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            using (pipe)
            using (var reader = new StreamReader(pipe, utf8NoBom, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
            using (var writer = new StreamWriter(pipe, utf8NoBom, leaveOpen: true) { AutoFlush = true })
            {
                while (!ct.IsCancellationRequested && pipe.IsConnected)
                {
                    string? line = await reader.ReadLineAsync(ct).ConfigureAwait(false);
                    if (line is null) break;
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    MotionResponse response;
                    try
                    {
                        var req = JsonSerializer.Deserialize<MotionRequest>(line);
                        response = req is null
                            ? MotionResponse.Fail(400, "Invalid request payload")
                            : _engine.ProcessRequest(req);
                    }
                    catch (Exception ex)
                    {
                        response = MotionResponse.Fail(500, ex.Message);
                    }

                    string outJson = JsonSerializer.Serialize(response);
                    await writer.WriteLineAsync(outJson).ConfigureAwait(false);
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch
        {
        }
        finally
        {
            int remaining = Interlocked.Decrement(ref _clientCount);
            ClientCountChanged?.Invoke(remaining);
        }
    }

    public void Dispose()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}
