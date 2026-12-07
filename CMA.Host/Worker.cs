using CMA.Collection;
using CMA.Communication;
using CMA.Core;

namespace CMA.Host;

public class Worker : BackgroundService
{
    private readonly ICoreWorker _coreWorker;
    private readonly ICommunicationWorker _communicationWorker;
    private readonly ICollectionWorker _collectionWorker;
    
    public Worker(ICoreWorker coreWorker, ICommunicationWorker communicationWorker, ICollectionWorker collectionWorker) {
        _coreWorker = coreWorker;
        _communicationWorker = communicationWorker;
        _collectionWorker = collectionWorker;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(
                1000,
                stoppingToken);
        }
    }
}