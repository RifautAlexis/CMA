using System.Threading.Channels;
using CMA.Contracts;

namespace CMA.Core;

public interface ICoreWorker : IManagedWorker
{
}

public class CoreWorker : ICoreWorker
{
    private readonly Channel<IBackplaneMessage> _pollerToCoreChannel;

    public CoreWorker(Channel<IBackplaneMessage> pollerToCoreChannel)
    {
        _pollerToCoreChannel = pollerToCoreChannel;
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

        while (await _pollerToCoreChannel.Reader.WaitToReadAsync(cancellationToken))
        {
            if (_pollerToCoreChannel.Reader.TryRead(out IBackplaneMessage item))
            {
                Console.WriteLine($"CoreWorker received item: {item}");
                switch (item)
                {
                    case DiscoveryMessage discoveryMessage:
                        // handle discoveryMessage
                        Console.WriteLine($"CoreWorker received discovery message: {discoveryMessage}");
                        break;
                    case CollectionMessage collectionMessage:
                        // handle collectionMessage
                        Console.WriteLine($"CoreWorker received collection message: {collectionMessage}");
                        break;
                }
            }
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CoreWorker stopped.");
        await Task.CompletedTask;
    }
}