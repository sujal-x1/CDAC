
// using System;
// using System.Linq;
// using System.Collections.Generic;

// namespace lecShi
// {
//     class ProductInfo
//     {
//         public string? Name { get; set; }
//         public string? Description { get; set; }
//         public int NumberInStock { get; set; }

//         public override string ToString()
//         {
//             return string.Format(
//                 "Name={0}, Description={1}, Number in Stock={2}",
//                 Name, Description, NumberInStock);
//         }
//     }

//     class Entry
//     {
//         static void Main(string[] args)
//         {
//             Console.WriteLine("***** Fun with Query Expressions *****\n");

//             ProductInfo[] itemsInStock =
//             {
//                 new ProductInfo { Name = "Mac's Coffee", Description = "Coffee with TEETH", NumberInStock = 24 },
//                 new ProductInfo { Name = "Milk Maid Milk", Description = "Milk cow's love", NumberInStock = 100 },
//                 new ProductInfo { Name = "Pure Silk Tofu", Description = "Bland as Possible", NumberInStock = 120 },
//                 new ProductInfo { Name = "Cruchy Pops", Description = "Cheezy, peppery goodness", NumberInStock = 2 },
//                 new ProductInfo { Name = "RipOff Water", Description = "From the tap to your wallet", NumberInStock = 100 },
//                 new ProductInfo { Name = "Classic Valpo Pizza", Description = "Everyone loves pizza!", NumberInStock = 73 }
//             };

//             // 1. Display all products
//             Console.WriteLine("\n--- All Products ---");

//             var allproduct = from i in itemsInStock
//                              select i;

//             foreach (var i in allproduct)
//             {
//                 Console.WriteLine(i.Name);
//             }

//             // 2. Anonymous objects: Select only Name and Description
//             Console.WriteLine("\n--- Anonymous Objects ---");

//             var b = from r in itemsInStock
//                     select new
//                     {
//                         name = r.Name,
//                         des = r.Description
//                     };

//             foreach (var item in b)
//             {
//                 Console.WriteLine($"{item.name} - {item.des}");
//             }

//             // 3. Products having exactly 100 items in stock
//             Console.WriteLine("\n--- Products With Stock = 100 ---");

//             var nameNdesc = from i in itemsInStock
//                             where i.NumberInStock == 100
//                             select new
//                             {
//                                 Name = i.Name,
//                                 Description = i.Description
//                             };

//             foreach (var i in nameNdesc)
//             {
//                 Console.WriteLine(i.Name + " " + i.Description);
//             }

//             // 4. Product names containing 's', ascending order
//             Console.WriteLine("\n--- Names Containing 's' (Ascending) ---");

//             var sInname = from i in itemsInStock
//                           where i.Name != null && i.Name.Contains('s')
//                           orderby i.Name ascending
//                           select i;

//             foreach (var i in sInname)
//             {
//                 Console.WriteLine(i.Name);
//             }

//             // 5. Product names containing 's', descending order
//             Console.WriteLine("\n--- Names Containing 's' (Descending) ---");

//             var sInnameDesc = from i in itemsInStock
//                               where i.Name != null && i.Name.Contains('s')
//                               orderby i.Name descending
//                               select i;

//             foreach (var i in sInnameDesc)
//             {
//                 Console.WriteLine(i.Name);
//             }
//         }
//     }
// }
