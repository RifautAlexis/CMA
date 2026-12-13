using System.Diagnostics;
using System.Threading.Channels;
using CMA.Contracts;

namespace CMA.BackplanePoller;

public class BackplanePollingScheduler
{
    private static readonly TimeSpan CycleInterval = TimeSpan.FromSeconds(3);
    
    private readonly BackplanePoller _backplanePoller = new();

    private readonly Channel<IBackplaneMessage> _pollerToCoreChannel;

    public BackplanePollingScheduler(Channel<IBackplaneMessage> pollerToCoreChannel)
    {
        _pollerToCoreChannel = pollerToCoreChannel;
    }

    /*
     * Starts the polling process.
     * It performs a polling cycle, which includes discovering slots and collecting data from occupied slots.
     * After each cycle, it waits for the remaining time of the cycle interval before starting the next cycle.
     */
    public async Task StartPollingAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var cycleStartedAt = Stopwatch.GetTimestamp();

            await RunPollingCycleAsync(cancellationToken);

            var elapsed = Stopwatch.GetElapsedTime(cycleStartedAt);
            var remaining = CycleInterval - elapsed;

            if (remaining > TimeSpan.Zero)
            {
                await Task.Delay(remaining, cancellationToken);
            }
        }
    }
    
    private async Task RunPollingCycleAsync(CancellationToken cancellationToken)
    {
        var discoveredSlots = await DiscoverAsync(cancellationToken);

        await _pollerToCoreChannel.Writer.WriteAsync(new DiscoveryMessage(discoveredSlots), cancellationToken);

        var slotsOccupied = discoveredSlots.Where(slot => slot.Status == SlotDiscoveryStatus.Present);

        foreach (var slot in slotsOccupied)
        {
            var moduleDataCollected = await CollectAsync(slot.Slot, slot.ModuleIdentity!, cancellationToken);
            
            if(moduleDataCollected is null)
            {
                Console.WriteLine($"Failed to collect data for slot {slot.Slot} with module identity {slot.ModuleIdentity}");
                continue;
            }

            await _pollerToCoreChannel.Writer.WriteAsync(
                new CollectionMessage(
                    slot.Slot,
                    slot.ModuleIdentity!,
                    moduleDataCollected), cancellationToken);
        }
    }

    private async Task<IEnumerable<SlotDiscoveryResult>> DiscoverAsync(CancellationToken cancellationToken)
    {
        var discoveringResult = await _backplanePoller.DiscoveryAsync(cancellationToken);

        foreach (var result in discoveringResult)
        {
            Console.WriteLine($"Slot: {result.Slot}, Status: {result.Status}, ModuleIdentity: {result.ModuleIdentity}");
        }

        return discoveringResult;
    }

    private async Task<ModuleCollectionResult?> CollectAsync(int slot, ModuleIdentity moduleIdentity, CancellationToken cancellationToken)
    {
        var moduleDataCollected = await _backplanePoller.CollectAsync(slot, cancellationToken);
        
        var isValid = ValidateCollectedData(moduleDataCollected, moduleIdentity);
        
        if(!isValid)
        {
            return null;
        }
        
        return moduleDataCollected;
    }
    
    private static bool ValidateCollectedData(ModuleCollectionResult? moduleDataCollected, ModuleIdentity expectedModuleIdentity)
    {
        if (moduleDataCollected == null ||
            !expectedModuleIdentity.IsSameAs(moduleDataCollected.ModuleIdentity))
        {
            return false;
        }

        return true;
    }
}