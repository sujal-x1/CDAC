
// using System;

// class Program
// {
//     // Method to check whether number is even
//     static bool IsEven(int num)
//     {
//         return num % 2 == 0;
//     }

//     // Method to calculate factorial
//     static long Factorial(int num)
//     {
//         long fact = 1;

//         for (int i = 1; i <= num; i++)
//         {
//             fact = fact * i;
//         }

//         return fact;
//     }

//     // Method to print square
//     static void Square(int num)
//     {
//         Console.WriteLine("Square = " + (num * num));
//     }

//     static void Main()
//     {
//         Console.Write("Enter a number: ");
//         int num = Convert.ToInt32(Console.ReadLine());

//         // Predicate: Returns Boolean value
//         Predicate<int> even = IsEven;

//         // Func: Returns a value
//         Func<int, long> factorial = Factorial;

//         // Action: Does not return any value
//         Action<int> square = Square;

//         // Calling delegates
//         Console.WriteLine("Is Even: " + even(num));

//         Console.WriteLine("Factorial = " + factorial(num));

//         square(num);
//     }
// }
