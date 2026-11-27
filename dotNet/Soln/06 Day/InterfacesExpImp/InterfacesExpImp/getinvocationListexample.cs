// namespace InterfacesExpImp;

// public class getinvocationListexample
// {
    
// }
// delegate int mydmath(int n);

// class deldemo
// {
//     public static int Sqr(int s)
//     {
//         int r = s * s;
//         return r;
//     }

//     public static int cube(int c)
//     {
//         int r = c * c * c;
//         return r;
//     }
// }
// class program
// {
//     public static void Main(string[] args)
//     {
//         mydmath ms = new mydmath(deldemo.Sqr);
//         ms += new mydmath(deldemo.cube);
        
//         ms(2);

//         foreach (mydmath a in ms.GetInvocationList()) 
//         Console.WriteLine(a.Method+" "+a.Invoke(2));
//     }
// }
