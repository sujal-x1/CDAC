
// using System;
// using System.Linq;

// namespace lecShi
// {
//     public class Linq
//     {
//         static string[] currentVidGames =
//         {
//             "Morrow",
//             "Hollow Knight",
//             "God of war",
//             "batman"
//         };

//         static void QueryStringWithEnumerableAndLambda()
//         {
//             Console.WriteLine("Using Enumerable / Lambda Expression");

//             var gamesWithSpaces = currentVidGames.Where(game => game.Contains(" "));

//             foreach (var game in gamesWithSpaces)
//             {
//                 Console.WriteLine(game);
//             }
//         }

//         static void QueryStringsWithEnumerableAndLambdas2()
//         {
//             Console.WriteLine("\n***** Using Enumerable / Lambda Expressions (Version 2) *****");

//             string[] currentVideoGames =
//             {
//                 "Morrowind",
//                 "Uncharted 2",
//                 "Fallout 3",
//                 "Daxter",
//                 "System Shock 2"
//             };

//             // 1. Filter games containing spaces
//             var gamesWithSpaces = currentVideoGames.Where(game => game.Contains(" "));
//             Console.WriteLine("-----1: " + gamesWithSpaces);

//             // 2. Sort the games alphabetically
//             var orderedGames = gamesWithSpaces.OrderBy(game => game);
//             Console.WriteLine("-----2: " + orderedGames);

//             // 3. Select the games
//             var subset = orderedGames.Select(game => game);
//             Console.WriteLine("-----3: " + subset);

//             // 4. Display the actual results
//             foreach (var game in subset)
//             {
//                 Console.WriteLine("Item: {0}", game);
//             }

//             Console.WriteLine();
//         }

//         public static void Main(string[] args)
//         {
//             QueryStringWithEnumerableAndLambda();

//             QueryStringsWithEnumerableAndLambdas2();
//         }
//     }
// }
