namespace DayLec;

public class InternalProtected
{
    
}

    public class Mymath
    {               
             internal protected void sqr(int a)
            {
                Console.WriteLine(a * a);
            }
            protected void cube(int n)
            {
                Console.WriteLine(n * n * n);
            }
    }
    public class Child : Mymath
    {
       public void useprotectedmethod()
        {
            cube(5);//protected
             sqr(2);//internal protected
        }
        public static void doj()
        {
            Mymath obj = new Mymath();
            obj.cube(55);// error since it is protected 
            obj.sqr(2);
       }
    }