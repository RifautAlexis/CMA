using Microsoft.Extensions.DependencyInjection;

namespace CMA.Core;

public static class CoreWorkerRegistration
{
    public static void AddCoreWorker(this IServiceCollection services)
    {
        services.AddSingleton<ICoreWorker, CoreWorker>();
    }
}