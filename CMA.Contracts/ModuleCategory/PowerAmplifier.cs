namespace CMA.Contracts.ModuleCategory;

public class PowerAmplifier() : ModuleIdentity(2)
{
    public double ForwardPower { get; set; }
    public double ReflectedPower { get; set; }
    public double Vswr { get; set; }
    public double Temperature { get; set; }
    public double SupplyVoltage { get; set; }
    public double Current { get; set; }
    public double RfInputPower { get; set; }
    public double Gain { get; set; }
    public double Efficiency { get; set; }
    public bool Enabled { get; set; }
    public bool RfOutputEnabled { get; set; }
    public bool PllLocked { get; set; }
    public bool OverTemperature { get; set; }
    public bool OverCurrent { get; set; }
    public bool VswrAlarm { get; set; }}