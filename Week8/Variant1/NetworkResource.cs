namespace Week8.Variant1;

public class NetworkResource : Resource, IDisposable
{
    public NetworkResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"Network connection '{Name}' is now open.");
    }

    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"Network connection '{Name}' is now closed.");
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine($"[Diagnostic] Dispose called for NetworkResource '{Name}'.");
    }
}