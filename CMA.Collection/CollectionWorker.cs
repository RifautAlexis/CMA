using System.Threading.Channels;
using CMA.Contracts;

namespace CMA.Collection;

public interface ICollectionWorker : IManagedWorker
{
}

public class CollectionWorker : ICollectionWorker
{
    private readonly Channel<int> _collectionToCoreChannel;

    public CollectionWorker(Channel<int> collectionToCoreChannel)
    {
        _collectionToCoreChannel = collectionToCoreChannel;
        Console.WriteLine("CollectionWorker initialized.");
    }

    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CollectionWorker starting.");
        return Task.CompletedTask;
    }
    
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CollectionWorker started.");

        while (!cancellationToken.IsCancellationRequested)
        {
            var randomNumber = (int)Math.Floor(new Random().NextDouble() * 100);
            
            await _collectionToCoreChannel.Writer.WriteAsync(randomNumber, cancellationToken);
            
            Console.WriteLine($"CollectionWorker sent item: {randomNumber}");
            
            await Task.Delay(3000, cancellationToken);
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CollectionWorker stopped.");
        await Task.CompletedTask;
    }
}