namespace CMA.Contracts;

public interface IBackplaneMessage;

public record DiscoveryMessage(IEnumerable<SlotDiscoveryResult> BackplaneDiscovered) : IBackplaneMessage;
public record CollectionMessage(int Slot, ModuleIdentity ModuleIdentity, ModuleCollectionResult DataCollected) : IBackplaneMessage;