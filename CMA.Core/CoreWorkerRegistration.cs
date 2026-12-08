using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;

namespace CMA.Core;

public static class CoreWorkerRegistration
{
    public static IServiceCollection AddCoreWorker(this IServiceCollection services, Channel<int> collectionToCoreChannel)
    {
        services.AddSingleton(collectionToCoreChannel);
        
        services.AddSingleton<ICoreWorker, CoreWorker>();

        return services;
    }
}