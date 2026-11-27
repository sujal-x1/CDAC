// namespace InterfacesExpImp;
//     delegate int sqr(int A);

// // declare a delegate int sqr parameter int ,
// // create a class calculator with 2 static method... 1> public static int mySqr(int no) , public int cube(int no);
// // above method will return square or cube of a number , using delegate use this method
// public class DelegateExample
// {
  
// }

// public class calculator
// {
//     public static int mySqr(int no)
//     {
//         return no*no;
//     }

//     public  int myCube(int no)
//     {
//         return no*no*no;
//     }


//     public static void Main(string[] args)
//     {
//         sqr s = new sqr(mySqr);
//         int r =s(5);
//         Console.WriteLine("square is  " + r);


//         calculator h = new calculator();
//         sqr c = new sqr(h.myCube);
//         int q = c(2);
//         Console.WriteLine("cube is  "+ q);
//     }
// }
