// namespace lecShi;
// using System.Collections.Generic;

// class Program
// {
//     static void Main(string[] args)
//     {
//         string str = "edac";
//         string rs = str.changefirstletter();
//         Console.WriteLine(rs);
//     }
// }

// public static class strhelp
// {
//     public static string changefirstletter(this string inp)
//     {
//         if (inp.Length > 0)
//         {
//             char[] char_arr = inp.ToCharArray();
//             char_arr[0] = char.IsUpper(char_arr[0]) ? char.ToLower(char_arr[0]) : char.ToUpper(char_arr[0]);
//             return new string(char_arr);
//         }
//         return inp;
//     }
// }