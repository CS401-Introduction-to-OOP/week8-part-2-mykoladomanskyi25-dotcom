namespace Week8.Variant1;

public class FileResource : Resource, IDisposable
{
    public FileResource(string name) : base(name)
    {
    }

    public override void Open()
    {
        IsOpen = true;
        Console.WriteLine($"File '{Name}' is now open.");
    }

    public override void Close()
    {
        IsOpen = false;
        Console.WriteLine($"File '{Name}' is now closed.");
    }

    public void Dispose()
    {
        Close();
        Console.WriteLine($"[Diagnostic] Dispose called for FileResource '{Name}'.");
    }
}