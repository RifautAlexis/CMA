using System.Threading.Channels;
using CMA.Contracts;

namespace CMA.Core;

public interface ICoreWorker : IManagedWorker
{
}

public class CoreWorker : ICoreWorker
{
    private readonly Channel<int> _collectionToCoreChannel;

    public CoreWorker(Channel<int> collectionToCoreChannel)
    {
        _collectionToCoreChannel = collectionToCoreChannel;
        Console.WriteLine("CoreWorker initialized.");
    }

    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CoreWorker starting.");
        return Task.CompletedTask;
    }
    
    public async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CoreWorker started.");

        while (await _collectionToCoreChannel.Reader.WaitToReadAsync(cancellationToken))
        {
            if (_collectionToCoreChannel.Reader.TryRead(out int item))
            {
                Console.WriteLine($"CoreWorker received item: {item}");
            }
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CoreWorker stopped.");
        await Task.CompletedTask;
    }
}