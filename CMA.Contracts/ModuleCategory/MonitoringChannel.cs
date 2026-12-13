namespace CMA.Contracts.ModuleCategory;

public class MonitoringChannel() : ModuleIdentity(3)
{
    public double ForwardPower { get; set; }
    public double ReflectedPower { get; set; }
    public double Vswr { get; set; }
    public bool Enabled { get; set; }
}