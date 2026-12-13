using Microsoft.Extensions.DependencyInjection;

namespace CMA.BackplanePoller;

public static class BackplanePollerWorkerRegistration
{
    public static IServiceCollection AddBackplanePollerWorker(this IServiceCollection services)
    {
        services.AddSingleton<IBackplanePollerWorker, BackplanePollerWorker>();

        return services;
    }
}