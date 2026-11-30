namespace Assigns07Day;

public class ActionNall
{
    
}
class Parent{

    Predicate<int>isEven =>(a)=>a%2==0;

	Action<int, int> add = (a, b) => { Console.WriteLine(a + b); };
	

	Func<string,bool> checkName=a=>{a=="google"? return true:return false};

	public static void Main(){
	Parent p = new Parent();
    Console.WriteLine(p.isEven(3));	
    p.add(23, 3);
	}
}