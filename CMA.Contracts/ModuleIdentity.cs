namespace CMA.Contracts;

public class ModuleIdentity(
    int moduleId
)
{
    public int ModuleId { get; } = moduleId;
    public required string FirmwareVersion { get; set; }
    public required string SerialNumber { get; set; }

    public ModuleIdentity(int moduleId,
                          string firmwareVersion,
                          string serialNumber)
        : this(moduleId)
    {
        ModuleId = moduleId;
        FirmwareVersion = firmwareVersion;
        SerialNumber = serialNumber;
    }

    public bool IsSameAs(ModuleIdentity other)
    {
        return ModuleId == other.ModuleId &&
               FirmwareVersion == other.FirmwareVersion &&
               SerialNumber == other.SerialNumber;
    }
}