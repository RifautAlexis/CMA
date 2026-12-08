namespace CMA.Contracts;

public interface IManagedWorker
{
    Task InitializeAsync(CancellationToken cancellationToken);
    Task ExecuteAsync(CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
}