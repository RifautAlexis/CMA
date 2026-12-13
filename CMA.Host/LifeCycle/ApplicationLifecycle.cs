namespace CMA.Host.LifeCycle;

public class ApplicationLifecycle(
    CoreComponent coreComponent,
    BackplanePollerComponent backplanePollerComponent,
    CommunicationComponent communicationComponent,
    IHostApplicationLifetime hostApplicationLifetime
)
    : IHostedService
{
    private CancellationTokenSource? _executionCancellation;
    private Task[] _executionTasks = [];
    private Task? _monitorTask;

    /*
     * Starts the application lifecycle by initializing and executing all components.
     */
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _executionCancellation = new CancellationTokenSource();
        var executionToken = _executionCancellation.Token;

        // Initialize the components
        await Task.WhenAll(
            communicationComponent.InitializeAsync(cancellationToken),
            coreComponent.InitializeAsync(cancellationToken),
            backplanePollerComponent.InitializeAsync(cancellationToken)
        );

        // Execute the components in desired order
        var coreTask = coreComponent.ExecuteAsync(executionToken);
        var backplanePollerTask = backplanePollerComponent.ExecuteAsync(executionToken);
        var communicationTask = communicationComponent.ExecuteAsync(executionToken);

        _executionTasks = [coreTask, backplanePollerTask, communicationTask];
        
        _monitorTask = MonitorWorkersAsync();

        Console.WriteLine("ApplicationLifecycle started.");
    }

    /*
     * Stops the application lifecycle by stopping all components and cancelling any ongoing tasks.
     */
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_executionCancellation is null)
        {
            return;
        }

        await _executionCancellation.CancelAsync();

        await communicationComponent.StopAsync(cancellationToken);
        await backplanePollerComponent.StopAsync(cancellationToken);
        await coreComponent.StopAsync(cancellationToken);

        try
        {
            await Task.WhenAll(_executionTasks);
        }
        catch (OperationCanceledException e) when (_executionCancellation.IsCancellationRequested)
        {
            // Expected shutdown. Do not treat as an error.
        }
        
        if(_monitorTask is not null)
        {
            await _monitorTask;
        }

        _executionCancellation.Dispose();
        _executionCancellation = null;

        _executionTasks = [];

        Console.WriteLine("ApplicationLifecycle stopped.");
    }

    /*
     * Monitors the execution tasks for any unexpected errors and cancels the execution if any occur.
     */
    private async Task MonitorWorkersAsync()
    {
        try
        {
            await Task.WhenAll(_executionTasks);
        }
        catch (OperationCanceledException _) when (_executionCancellation?.IsCancellationRequested == true)
        {
            // Expected shutdown. Do not treat as an error.
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unexpected error in worker tasks: {e}");
            
            await _executionCancellation?.CancelAsync();
        
            hostApplicationLifetime.StopApplication();
        }
    }
}