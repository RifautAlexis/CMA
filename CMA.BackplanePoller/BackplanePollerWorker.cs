using System.Threading.Channels;
using CMA.Contracts;

namespace CMA.BackplanePoller;

public interface IBackplanePollerWorker : IManagedWorker
{
}

public class BackplanePollerWorker(
    Channel<IBackplaneMessage> pollerToCoreChannel
) : IBackplanePollerWorker
{
    private BackplanePollingScheduler _backplanePollingScheduler;

    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        _backplanePollingScheduler = new BackplanePollingScheduler(pollerToCoreChannel);
        return Task.CompletedTask;
    }
    
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        await _backplanePollingScheduler.StartPollingAsync(cancellationToken);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }
}