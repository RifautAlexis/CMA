using CMA.Collection;
using CMA.Communication;
using CMA.Core;
using CMA.Host;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddCoreWorker();
builder.Services.AddCommunicationWorker();
builder.Services.AddCollectionWorker();

var host = builder.Build();
host.Run();