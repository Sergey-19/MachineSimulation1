namespace MachineSimulation.Core;

public interface IMachineScenario
{
    MachineType Type { get; }
    string Title { get; }
    string Description { get; }
    List<AxisState> Axes { get; }
    List<CylinderState> Cylinders { get; }
    List<IoChannelInfo> DigitalInputs { get; }
    List<IoChannelInfo> DigitalOutputs { get; }
    int GoodCount { get; }
    int NgCount { get; }
    string StatusMessage { get; set; }

    void Reset();
    void Step(double dtSeconds, bool eStopActive);
    void SetDigitalInputManual(int channel, bool value);
    void TriggerCustomAction(string actionName);
}
