using System.Threading.Channels;
using CMA.BackplanePoller;
using CMA.Communication;
using CMA.Contracts;
using CMA.Core;
using CMA.Host.LifeCycle;

var builder = Host.CreateApplicationBuilder(args);

// Create a bounded channel for communication between BackplanePollerWorker and CoreWorker
var backplanePollerToCoreChannel = Channel.CreateBounded<IBackplaneMessage>(new BoundedChannelOptions(100)
{
    FullMode = BoundedChannelFullMode.Wait,
    SingleReader = true,
    SingleWriter = true,
});
builder.Services.AddSingleton(backplanePollerToCoreChannel);

// Register worker services
builder.Services.AddCoreWorker();
builder.Services.AddBackplanePollerWorker();
builder.Services.AddCommunicationWorker();

// Register component services
builder.Services.AddSingleton<CoreComponent>();
builder.Services.AddSingleton<BackplanePollerComponent>();
builder.Services.AddSingleton<CommunicationComponent>();

// Register the application lifecycle service
builder.Services.AddHostedService<ApplicationLifecycle>();


var host = builder.Build();

await host.StartAsync(); // host.Run();

await host.WaitForShutdownAsync();

await host.StopAsync();