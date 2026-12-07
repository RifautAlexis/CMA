namespace CMA.Communication;

public interface ICommunicationWorker
{
    
}

public class CommunicationWorker : ICommunicationWorker
{
    public CommunicationWorker()
    {
        Console.WriteLine("CommunicationWorker initialized.");
    }
}