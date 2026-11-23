//create a class calculator , having 2 method square and cube which will return sqr and cube of a number resply
namespace Task01
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Calculator c = new Calculator();
            int r1 = c.cube(3);
            int r2 = c.Sqr(2);
           Console.WriteLine( r1+" "+ "hello");
           Console.WriteLine("{0} {1}",r1 , r2);
            Console.WriteLine(c);
        }
    }
}
