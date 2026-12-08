using System.Threading.Channels;
using CMA.Collection;
using CMA.Communication;
using CMA.Core;
using CMA.Host;
using CMA.Host.LifeCycle;

var builder = Host.CreateApplicationBuilder(args);

// Create a bounded channel for communication between CollectionWorker and CoreWorker
var collectionToCoreChannel = Channel.CreateBounded<int>(new BoundedChannelOptions(100)
{
    FullMode = BoundedChannelFullMode.Wait,
    SingleReader = true,
    SingleWriter = true,
});

// Register worker services
builder.Services.AddCoreWorker(collectionToCoreChannel);
builder.Services.AddCollectionWorker(collectionToCoreChannel);
builder.Services.AddCommunicationWorker();

// Register component services
builder.Services.AddSingleton<CoreComponent>();
builder.Services.AddSingleton<CollectionComponent>();
builder.Services.AddSingleton<CommunicationComponent>();

// Register the application lifecycle service
builder.Services.AddHostedService<ApplicationLifecycle>();


var host = builder.Build();

await host.StartAsync(); // host.Run();

await host.WaitForShutdownAsync();

await host.StopAsync();