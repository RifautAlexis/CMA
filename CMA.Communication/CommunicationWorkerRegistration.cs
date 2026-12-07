using Microsoft.Extensions.DependencyInjection;

namespace CMA.Communication;

public static class CommunicationWorkerRegistration
{
    public static void AddCommunicationWorker(this IServiceCollection services)
    {
        services.AddSingleton<ICommunicationWorker, CommunicationWorker>();
    }
}