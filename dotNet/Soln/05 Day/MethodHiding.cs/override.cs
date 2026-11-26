
// using System;

// namespace DayLec
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             shape s1 = new triangle(5, 5);
//             Console.WriteLine("Triangle Area: " + s1.area());

//             s1 = new rectangle(4, 2);
//             Console.WriteLine("Rectangle Area: " + s1.area());

//             Console.ReadLine();
//         }
//     }

//     class shape
//     {
//         public int H;
//         public int W;

//         public shape(int h, int w)
//         {
//             H = h;
//             W = w;
//         }

//         public virtual double area()
//         {
//             return 0;
//         }
//     }

//     class rectangle : shape
//     {
//         public rectangle(int p, int q) : base(p, q)
//         {
//         }

//         public override double area()
//         {
//             return H * W;
//         }
//     }

//     class triangle : shape
//     {
//         public triangle(int p, int q) : base(p, q)
//         {
//         }

//         public override double area()
//         {
//             return (H * W) / 2.0;
//         }
//     }
// }