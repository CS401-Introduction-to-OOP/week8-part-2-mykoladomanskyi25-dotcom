namespace Week8.Variant2;

public static class BoxingTester
{
    public static void Test()
    {
        int a = 10;
        object b = a;
        int c = (int)b;
        
        Console.WriteLine($"a: {a}, b: {b}, c: {c}");
        Console.WriteLine("Explanation:");
        Console.WriteLine("- 'a' is on the stack.");
        Console.WriteLine("- 'b' causes boxing: value is moved to the heap.");
        Console.WriteLine("- 'c' causes unboxing: value is moved back to the stack.");
    }
}