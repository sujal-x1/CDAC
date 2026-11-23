using System;
namespace BasicDataTypes{
    class Program
    {
        static void Main(string[] args)
        {
            bool b = new bool();
            int i = new int();
            double d = new double();
            d = 12.0;
            double pd = 12.0;
            DateTime dt = new DateTime();

            Console.WriteLine(b.GetType());
            Console.WriteLine(b.GetType().BaseType);
            Console.WriteLine(b.GetType().BaseType.BaseType);
        }
    }
}