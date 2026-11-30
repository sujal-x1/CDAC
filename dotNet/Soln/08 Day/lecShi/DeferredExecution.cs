// using System;
// using System.Linq;
// using System.Collections.Generic;

// namespace lecShi
// {
//     public class DeferredExecution
//     {
//         static int[] numbers = { 1, 2, 4, 5, 6, 7, 8, 9 };

//         static void ImmediateExecution()
//         {
//             // Convert LINQ result into an array
//             int[] subsetAsIntArray =
//                 (from i in numbers
//                  where i < 7
//                  select i).ToArray();

//             // Convert LINQ result into a List
//             List<int> subsetAsListOfInts =
//                 (from i in numbers
//                  where i < 7
//                  select i).ToList();
                 
//             //shortened
//             List<int>result =numbers.Where<int>((n)=>n<7).Select(n=>n).ToList();


//             Console.WriteLine("Array:");
//             foreach (var i in subsetAsIntArray)
//                 Console.WriteLine(i);

//             Console.WriteLine("List:");
//             foreach (var i in subsetAsListOfInts)
//                 Console.WriteLine(i);

//         }

//         public static void Main(string[] args)
//         {
//             ImmediateExecution();
//         }
//     }
// }