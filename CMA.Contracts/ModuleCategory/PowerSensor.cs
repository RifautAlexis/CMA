namespace CMA.Contracts.ModuleCategory;

public class PowerSensor() : ModuleIdentity(1)
{
    public double ForwardPower { get; init; }
    public double ReflectedPower { get; init; }
    public double Vswr { get; init; }
    public double Temperature { get; init; }
}