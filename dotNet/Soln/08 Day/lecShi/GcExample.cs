
using System;

namespace SimpleGC
{
    class Car
    {
        public string Name { get; set; }
        public int Speed { get; set; }

        public Car()
        {
            Name = "Default Car";
            Speed = 0;
        }

        public Car(string name, int speed)
        {
            Name = name;
            Speed = speed;
        }

        public override string ToString()
        {
            return $"Car Name: {Name}, Speed: {Speed}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car refToMyCar = new Car("Zippy", 100);

            Console.WriteLine(refToMyCar.ToString());

            // Print generation of refToMyCar
            Console.WriteLine("\nGeneration of refToMyCar is: {0}",
                GC.GetGeneration(refToMyCar));

            // Create a lot of objects
            object[] tonsOfObjects = new object[90000];

            for (int i = 0; i < 90000; i++)
            {
                tonsOfObjects[i] = new object();
                MakeACar();
            }

            // Collect only Gen 0 objects
            GC.Collect(0, GCCollectionMode.Forced);

            GC.WaitForPendingFinalizers();

            // Print generation of refToMyCar
            Console.WriteLine("\nGeneration of refToMyCar is: {0}",
                GC.GetGeneration(refToMyCar));

            // Check whether tonsOfObjects[0] is alive
            if (tonsOfObjects[0] != null)
            {
                Console.WriteLine("Generation of tonsOfObjects[0] is: {0}",
                    GC.GetGeneration(tonsOfObjects[0]));
            }
            else
            {
                Console.WriteLine("tonsOfObjects[0] is no longer alive.");
            }

            // Print collection counts
            Console.WriteLine("\nGen 0 has been swept {0} times",
                GC.CollectionCount(0));

            Console.WriteLine("Gen 1 has been swept {0} times",
                GC.CollectionCount(1));

            Console.WriteLine("Gen 2 has been swept {0} times",
                GC.CollectionCount(2));

            Console.ReadLine();
        }

        static void MakeACar()
        {
            // Create a Car object
            Car myCar = new Car();

            Console.WriteLine("Generation of myCar is: {0}",
                GC.GetGeneration(myCar));

            // Remove reference
            myCar = null;
        }
    }
}
