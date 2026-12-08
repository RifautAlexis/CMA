using CMA.Contracts;

namespace CMA.Communication;

public interface ICommunicationWorker : IManagedWorker
{
    
}

public class CommunicationWorker : ICommunicationWorker
{
    public Task InitializeAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CommunicationWorker started.");
        return Task.CompletedTask;
    }

    public Task ExecuteAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CommunicationWorker executing.");
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("CommunicationWorker stopped.");
        await Task.CompletedTask;
    }
}