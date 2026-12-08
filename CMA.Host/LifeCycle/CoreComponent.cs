using CMA.Core;

namespace CMA.Host.LifeCycle;

public class CoreComponent(ICoreWorker worker): IComponent
{
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        // Implementation for initializing the CoreComponent
        return worker.InitializeAsync(cancellationToken);
    }
    
    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        // Implementation for executing the CoreComponent
        return worker.ExecuteAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        // Implementation for stopping the CoreComponent
        return worker.StopAsync(cancellationToken);
    }
}