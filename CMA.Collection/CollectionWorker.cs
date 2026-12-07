namespace CMA.Collection;

public interface ICollectionWorker
{
}

public class CollectionWorker : ICollectionWorker
{
    public CollectionWorker()
    {
        Console.WriteLine("CollectionWorker initialized.");
    }
}