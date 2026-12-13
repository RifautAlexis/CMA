using CMA.BackplanePoller;

namespace CMA.Host.LifeCycle;


public class BackplanePollerComponent(IBackplanePollerWorker worker): IComponent
{
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        // Implementation for initializing the BackplanePollerComponent
        return worker.InitializeAsync(cancellationToken);
    }
    
    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        // Implementation for executing the BackplanePollerComponent
        return worker.ExecuteAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        // Implementation for stopping the BackplanePollerComponent
        return worker.StopAsync(cancellationToken);
    }
}