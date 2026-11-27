// namespace InterfacesExpImp;
//     delegate int sqr(int A);

// // declare a delegate int sqr parameter int ,
// // create a class calculator with 2 static method... 1> public static int mySqr(int no) , public int cube(int no);
// // above method will return square or cube of a number , using delegate use this method
// public class MulticastDeligate
// {
  
// }

// public class calculator
// {
//     public static int mySqr(int no)
//     {
//         return no*no;
//     }

//     public static int myCube(int no)
//     {
//         return no*no*no;
//     }


//     public static void Main(string[] args)
//     {
//         sqr s1,s2,s3;
        
//         s2 = (mySqr);//deligate reference s2 points to the mysqr method
//         s3 = (myCube);//deligate reference s3 points to the mycube method
        
//         s1 = s2;//gets mysqr
//         s1 += s3;//also gets mycube
//        Console.WriteLine(s1(2));//gives out the latest method
//        s1 -= s3; //removes the deligate pointing to the method
//        Console.WriteLine(s1(2)); //gives the output with the remaining method in the deligate
//     }
// }
