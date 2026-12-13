namespace CMA.Contracts;

public class SlotDiscoveryResult
{
    public int Slot { get; set; }
    public ModuleIdentity? ModuleIdentity { get; set; }
    public SlotDiscoveryStatus Status { get; set; }
}

public enum SlotDiscoveryStatus
{
    Empty,
    Present
}