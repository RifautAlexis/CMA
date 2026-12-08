using CMA.Communication;

namespace CMA.Host.LifeCycle;

public class CommunicationComponent(ICommunicationWorker worker): IComponent
{
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        // Implementation for initializing the CommunicationComponent
        return worker.InitializeAsync(cancellationToken);
    }
    
    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        // Implementation for executing the CommunicationComponent
        return worker.ExecuteAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        // Implementation for stopping the CommunicationComponent
        return worker.StopAsync(cancellationToken);
    }
}