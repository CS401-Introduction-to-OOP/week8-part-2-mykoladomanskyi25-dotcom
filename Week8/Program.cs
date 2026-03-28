using Week8.Variant3;

class Program
{
    public static void Main()
    {
        var container = new DataContainer<DataItem>();

        for (int i = 0; i < 10000; i++)
        {
            var item = new DataItem
            {
                Id = $"item-{i}",
                Payload = new byte[1024]
            };
            container.AddItem(item);
        }

        Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");

        GC.Collect();

        Console.WriteLine("GC.Collect() was called.");
        Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");
        Console.WriteLine("Explanation: GC.Collect() forces garbage collection, but our objects are still stored in the list (container). Since they are reachable, the GC does not delete them, and the total size remains the same.");
    }
    
}