
// using System;

// public class rogram
// {
//     // 1. Sum of digits using out
//     static int SumDigits(int no, out int count)
//     {
//         int sum = 0;
//         count = 0;

//         no = Math.Abs(no);

//         while (no > 0)
//         {
//             int digit = no % 10;
//             sum += digit;
//             count++;
//             no /= 10;
//         }

//         return sum;
//     }


//     // 2. Get factors using out
//     static int[] GetFactors(int no, out int count)
//     {
//         int[] factors = new int[Math.Abs(no)];
//         count = 0;

//         no = Math.Abs(no);

//         for (int i = 1; i <= no; i++)
//         {
//             if (no % i == 0)
//             {
//                 factors[count] = i;
//                 count++;
//             }
//         }

//         return factors;
//     }


//     // 3. Swap using ref
//     static void Swap(ref int a, ref int b)
//     {
//         int temp = a;
//         a = b;
//         b = temp;
//     }


//     // 4. Sum using params
//     static int Sum(params int[] nums)
//     {
//         int total = 0;

//         foreach (int n in nums)
//         {
//             total += n;
//         }

//         return total;
//     }


//     // 5. Method overloading - int
//     static int Add(int a, int b)
//     {
//         return a + b;
//     }


//     // 6. Method overloading - double
//     static double Add(double a, double b)
//     {
//         return a + b;
//     }


//     // 7. Optional parameters
//     static void Display(string name, int age = 18, string city = "Mumbai")
//     {
//         Console.WriteLine($"Name: {name}");
//         Console.WriteLine($"Age: {age}");
//         Console.WriteLine($"City: {city}");
//     }


//     public static void Main(string[] args)
//     {
//         // SumDigits
//         int count;
//         int result = SumDigits(12345, out count);

//         Console.WriteLine("Sum of digits: " + result);
//         Console.WriteLine("Digit count: " + count);


//         // GetFactors
//         int[] factors = GetFactors(12, out count);

//         Console.Write("Factors: ");

//         for (int i = 0; i < count; i++)
//         {
//             Console.Write(factors[i] + " ");
//         }

//         Console.WriteLine("\nFactor count: " + count);


//         // Swap
//         int x = 10;
//         int y = 20;

//         Swap(ref x, ref y);

//         Console.WriteLine("After swapping:");
//         Console.WriteLine("x = " + x);
//         Console.WriteLine("y = " + y);


//         // Params
//         Console.WriteLine("Sum using params: " + Sum(10, 20, 30, 40));


//         // Method overloading
//         Console.WriteLine("Integer Add: " + Add(10, 20));
//         Console.WriteLine("Double Add: " + Add(10.5, 20.5));


//         // Optional parameters with named arguments
//         Display(name: "Sujal", city: "Pune", age: 21);

//         // Using default optional parameters
//         Display(name: "Rahul");
//     }
// }
