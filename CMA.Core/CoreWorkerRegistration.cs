using Microsoft.Extensions.DependencyInjection;

namespace CMA.Core;

public static class CoreWorkerRegistration
{
    public static IServiceCollection AddCoreWorker(this IServiceCollection services)
    {
        services.AddSingleton<ICoreWorker, CoreWorker>();

        return services;
    }
}