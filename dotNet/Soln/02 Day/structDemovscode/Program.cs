using System.Runtime.CompilerServices;

struct MyStruct
{
    public int x, y;

    public MyStruct()
    {
        
    }
    public MyStruct(int x)
    {
        this.x = x;
    }

    internal void Print()
    {
        Console.WriteLine($"x = {x}, y={y}");
    }
}

internal class Program
{
    private static void Main(string [] args)
    {
        Console.WriteLine("Hello World");
        MyStruct myStruct1 = new MyStruct(10);
        myStruct1.Print();

        MyStruct myStruct2 = new MyStruct();
        myStruct2.Print();
    }
}