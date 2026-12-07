using Microsoft.Extensions.DependencyInjection;

namespace CMA.Collection;

public static class CollectionWorkerRegistration
{
    public static void AddCollectionWorker(this IServiceCollection services)
    {
        services.AddSingleton<ICollectionWorker, CollectionWorker>();
    }
}