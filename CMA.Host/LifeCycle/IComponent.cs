namespace CMA.Host.LifeCycle;

public interface IComponent
{
    Task InitializeAsync(CancellationToken cancellationToken);
    Task ExecuteAsync(CancellationToken cancellationToken);
    Task StopAsync(CancellationToken cancellationToken);
}