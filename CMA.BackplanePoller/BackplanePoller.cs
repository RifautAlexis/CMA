using CMA.BackplanePoller.Simulation;
using CMA.Contracts;

namespace CMA.BackplanePoller;

public class BackplanePoller
{
    private readonly BackplaneSimulator _backplaneSimulator = new();
    private Dictionary<int, SimulatedModule?> BackplaneSimulated => _backplaneSimulator.Backplane;

    public Task<IReadOnlyList<SlotDiscoveryResult>> DiscoveryAsync(CancellationToken cancellationToken)
    {
        var result = new List<SlotDiscoveryResult>();

        foreach (var slot in BackplaneSimulated.Keys.Order())
        {
            var currentSlot = BackplaneSimulated[slot];
            
            var isSlotEmpty = currentSlot == null;
            ModuleIdentity? moduleIdentity = isSlotEmpty
                ? null
                : new ModuleIdentity(currentSlot!.ModuleId)
                {
                    FirmwareVersion = currentSlot!.FirmwareVersion,
                    SerialNumber = currentSlot!.SerialNumber
                };
            var slotStatus = isSlotEmpty ? SlotDiscoveryStatus.Empty : SlotDiscoveryStatus.Present;

            result.Add(
                new SlotDiscoveryResult
                {
                    Slot = slot,
                    ModuleIdentity = moduleIdentity,
                    Status = slotStatus,
                });
        }

        return Task.FromResult<IReadOnlyList<SlotDiscoveryResult>>(result.AsReadOnly());
    }
    
    public Task<ModuleCollectionResult?> CollectAsync(int slot, CancellationToken cancellationToken)
    {
        if (!BackplaneSimulated.TryGetValue(
                slot,
                out var module) || module == null)
        {
            return Task.FromResult<ModuleCollectionResult?>(null);
        }

        var moduleIdentity = new ModuleIdentity(module.ModuleId)
        {
            FirmwareVersion = module.FirmwareVersion,
            SerialNumber = module.SerialNumber
        };

        return Task.FromResult<ModuleCollectionResult?>(
            new ModuleCollectionResult(
                slot,
                moduleIdentity,
                module.Data
            ));

    }
}