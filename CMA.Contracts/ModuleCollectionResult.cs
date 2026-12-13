using CMA.Contracts.ModuleCategory;

namespace CMA.Contracts;

// public interface ModuleCollectionResult
// {
//     public int Slot { get; set; }
//     public ModuleIdentity ModuleIdentity { get; set; }
//     public ModuleCompatible Data { get; set; }
// }

public record ModuleCollectionResult(
    int Slot,
    ModuleIdentity ModuleIdentity,
    ModuleCompatible Data);