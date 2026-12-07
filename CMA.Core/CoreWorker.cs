using System.ComponentModel;

namespace CMA.Core;

public interface ICoreWorker
{
}

public class CoreWorker : ICoreWorker
{
    public CoreWorker()
    {
        Console.WriteLine("CoreWorker initialized.");
    }
}