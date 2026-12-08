using CMA.Collection;

namespace CMA.Host.LifeCycle;


public class CollectionComponent(ICollectionWorker worker): IComponent
{
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        // Implementation for initializing the CollectionComponent
        return worker.InitializeAsync(cancellationToken);
    }
    
    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        // Implementation for executing the CollectionComponent
        return worker.ExecuteAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        // Implementation for stopping the CollectionComponent
        return worker.StopAsync(cancellationToken);
    }
}