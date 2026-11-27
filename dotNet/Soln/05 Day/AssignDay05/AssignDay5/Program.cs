
using System;

public interface Intf1
{
    // Default interface method
    void Show()
    {
        Console.WriteLine("I am from Interface 1");
    }
}

public interface Intf2
{
    void Show();
}

public class Implementor : Intf1, Intf2
{
    // Implicit implementation of Intf2
    public void Show()
    {
        Console.WriteLine("I am from Interface 2");
    }

    // Explicit implementation of Intf1
    void Intf1.Show()
    {
        Console.WriteLine("Explicit implementation of Interface 1");
    }

    public static void Main(string[] args)
    {
        Implementor obj = new Implementor();

        // Implicit implementation
        obj.Show();

        // Explicit implementation
        Intf1 a = obj;
        a.Show();

        // Accessing default interface method
        // through interface reference
        Intf1 b = new Implementor();
        b.Show();
    }
}
