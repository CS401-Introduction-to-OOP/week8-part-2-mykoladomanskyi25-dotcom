
using Week8.Variant2;

class Program
{
    public static void Main()
    {
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;
        p2.X = 10;

        p1.Print();
        p2.Print();
        Console.WriteLine("Analysis: Structs are copied by value. Changing p2 did NOT affect p1.");
        Console.WriteLine();

        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;
        r2.X = 10;

        r1.Print();
        r2.Print();
        Console.WriteLine("Analysis: Classes are copied by reference. Changing r2 ALSO changed r1.");
        Console.WriteLine();

        BoxingTester.Test();
    }
    
}


