// namespace AllCodes;
// delegate void wd(double x , double bal, string nm);

// abstract class Account
// {
//     public event wd wdevent;

//     static int id;
//     int Accid;
//     string name;
//     double balance;
//     protected const double minbal = 1000;

//     public abstract void withdraw(double a);

//     public Account(string name, double balance){
//     Accid = ++id;
//     Name = name;
//     Balance = balance;
// }

// public string Name
// {
//         get;
//         set;
// }

// public double Balance
// {
//         get;set;
// }

// public void deposit(double a)
// {
//     Balance = Balance+a;
// }

// public void OnWithdraw(double a, double Balance, string Name)
// {
//     if (wdevent != null)
//         {
//             wdevent(a,Balance,Name);
//     }
// }
// }

// class Program
// {
//     public static void Main(string[] args)
//     {
//         Message m = new Message();

//         Account[] a = new Account[3];

//         a[0] = new Saving("A", 35000);
//         a[1] = new Saving("B", 18000);
//         a[2] = new Current("C", 40000);

//         for (int i = 0; i < a.Length; i++)
//         {
//             a[i].wdevent += m.email;
//             a[i].wdevent += m.mobile;
//         }

//         a[0].deposit(10000);
//         a[1].withdraw(1000);
//         a[2].withdraw(12000);
//     }
// }

// class Current : Account
// {
//     public Current(string name, double bal) : base(name,bal)
//     {
        
//     }
//     public override void withdraw(double A)
//     {
//         Balance = Balance - A;
//         OnWithdraw(A,Balance,Name);
//     }
// }

// class Saving : Account
// {
//     public Saving(string name, double bal):base(name,bal)
//     {
        
//     }

//     public override void withdraw(double a)
//     {
//         Balance = Balance - a;
//         OnWithdraw(a,Balance,Name);
//     }

    

// }


// class Message
//     {
//         public void email(double a, double Balance, string name)
//         {
//   Console.WriteLine("E-mail : Amount withdrawn : {0} new bal={1} name={2}", a, Balance, name);
//         }

//         public void mobile(double a, double Balance, string name)
//         {
//  Console.WriteLine("Mobile : Amount withdrawn : {0}new bal={1} name={2}", a, Balance, name);
//         }
//     }




