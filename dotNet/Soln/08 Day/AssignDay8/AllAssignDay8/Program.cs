using System;
using System.Linq;
using System.Collections.Generic;

// write anonymous method to return square and cube of a number, using anonymous method
// solve above program again using lambda expression
delegate int delhi(int a);
delegate int billi(int a);
class Classy
{   //square anonymous
    static delhi di = delegate(int a)
    {
        return (a*a);
    };

    //cube anonymous
    static delhi di1 = delegate(int a)
    {
        return (a*a*a);
    };

    static billi b1 = (a) => a * a; 
    
    static billi b2 = (a)=>(a*a*a);



    public static void Main(string[] args)
    {
        Console.WriteLine("anony cube is ");
        Console.WriteLine(di1(3)); 
        Console.WriteLine("anony square is ");
        Console.WriteLine(di(2));

        Console.WriteLine("now with the lambda functions ");
        Console.WriteLine("lambda square");
        Console.WriteLine(b1(2));
        Console.WriteLine("lambda cube");
        Console.WriteLine(b2(3));

        Console.WriteLine("It's done Bro 😎");


    }
}