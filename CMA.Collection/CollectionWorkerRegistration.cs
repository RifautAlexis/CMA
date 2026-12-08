using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;

namespace CMA.Collection;

public static class CollectionWorkerRegistration
{
    public static IServiceCollection AddCollectionWorker(this IServiceCollection services, Channel<int> collectionToCoreChannel)
    {
        services.AddSingleton(collectionToCoreChannel);
        
        services.AddSingleton<ICollectionWorker, CollectionWorker>();

        return services;
    }
}