using CMA.Contracts;
using CMA.Contracts.ModuleCategory;

namespace CMA.BackplanePoller.Simulation;

public class SimulatedModule
{
    public int ModuleId { get; init; }
    public required string FirmwareVersion { get; init; }
    public required string SerialNumber { get; init; }
    public ModuleCompatible Data { get; init; }

    public static readonly SimulatedModule MonitoringChannel = new ()
    {
        ModuleId = 1,
        FirmwareVersion = "1.0.0",
        SerialNumber = "MC-001",
        Data = new MonitoringChannel
        {
            FirmwareVersion = "1.0.0",
            SerialNumber = "MC-001",
            ForwardPower = 1.0,
            ReflectedPower = 1.0,
            Vswr = 1.0,
            Enabled = true
        }
    };

    public static readonly SimulatedModule PowerAmplifier = new ()
    {
        ModuleId = 2,
        FirmwareVersion = "1.0.0",
        SerialNumber = "PA-001",
        Data = new PowerAmplifier
        {
            FirmwareVersion = "1.0.0",
            SerialNumber = "PA-001",
            ForwardPower = 1.0,
            ReflectedPower = 1.0,
            Vswr = 1.0,
            Temperature = 25.0,
            SupplyVoltage = 3.3,
            Current = 0.5,
            RfInputPower = 1.0,
            Gain = 10.0,
            Efficiency = 0.8,
            Enabled = true,
            RfOutputEnabled = true,
            PllLocked = true,
            OverTemperature = false,
            OverCurrent = false,
            VswrAlarm = false
        }
    };

    public static readonly SimulatedModule PowerSensor = new ()
    {
        ModuleId = 3,
        FirmwareVersion = "1.0.0",
        SerialNumber = "PS-001",
        Data = new PowerSensor
        {
            FirmwareVersion = "1.0.0",
            SerialNumber = "PS-001",
            ForwardPower = 1.0,
            ReflectedPower = 1.0,
            Vswr = 1.0,
            Temperature = 25.0
        }
    };
}