
// using System;

// public class Account
// {
//     readonly int id;
//     string name;
//     double balance;

//     static double interest = 0.07;
//     static int objCnt;

//     static Account()
//     {
//         Console.WriteLine("Sujal's Bank Of India");
//     }

//     public string Name
//     {
//         get
//         {
//             return name;
//         }

//         set
//         {
//             if (value != null && value.Length > 3 && value.Length < 16)
//             {
//                 this.name = value;
//             }
//             else
//             {
//                 throw new Exception("Invalid name length");
//             }
//         }
//     }

//     public double Balance
//     {
//         get
//         {
//             return balance;
//         }

//         set
//         {
//             if (value < 0)
//             {
//                 throw new Exception("Invalid balance");
//             }
//             else
//             {
//                 balance = value;
//             }
//         }
//     }

//     public void deposit(double amt)
//     {
//         if (amt <= 0)
//         {
//             throw new Exception("Invalid deposit amount");
//         }

//         this.Balance += amt;
//     }

//     public virtual void withdraw(double amt)
//     {
//         if (Balance - amt >= 1000)
//         {
//             this.Balance -= amt;
//         }
//         else
//         {
//             throw new Exception("Minimum balance of 1000 required");
//         }
//     }

//     public static void CalculateInterest(Account a)
//     {
//         double inte = a.Balance * interest;
//         Console.WriteLine("Interest = " + inte);
//     }

//     public Account(string naam, double baln)
//     {
//         if (objCnt < 3)
//         {
//             this.Name = naam;
//             this.Balance = baln;
//             this.id = ++objCnt;
//         }
//         else
//         {
//             throw new Exception("Too many objects made");
//         }
//     }

//     public override string ToString()
//     {
//         return $"ID={id}, Name={Name}, Balance={Balance}";
//     }
// }


// public class SavingAccount : Account
// {
//     const int minbal = 1000;

//     public SavingAccount(string name, double bal) : base(name, bal)
//     {
//         Console.WriteLine("In child SavingAccount constructor");
//     }

//     public override void withdraw(double amt)
//     {
//         if (amt > 0 && Balance - amt >= minbal)
//         {
//             Balance -= amt;
//         }
//         else
//         {
//             throw new Exception("Minimum balance of 1000 required");
//         }
//     }
// }


// public class CurrentAccount : Account
// {
//     public CurrentAccount(string name, double bal) : base(name, bal)
//     {
//         Console.WriteLine("In child CurrentAccount constructor");
//     }

//     public override void withdraw(double amt)
//     {
//         if (amt > 0)
//         {
//             Balance -= amt;
//         }
//         else
//         {
//             throw new Exception("Invalid withdrawal amount");
//         }
//     }
// }


// public class Program
// {
//     public static void Main(string[] args)
//     {
//         try
//         {
//             SavingAccount s1 = new SavingAccount("Sujal", 10000);

//             CurrentAccount c1 = new CurrentAccount("Rahul", 5000);

//             SavingAccount s2 = new SavingAccount("Amit", 8000);

//             // Fourth account will throw an exception
//             // SavingAccount s3 = new SavingAccount("Rohan", 6000);

//             Console.WriteLine("\nAccount Details:");

//             Console.WriteLine(s1);
//             Console.WriteLine(c1);
//             Console.WriteLine(s2);

//             Console.WriteLine("\nTransactions:");

//             s1.deposit(2000);
//             s1.withdraw(3000);

//             c1.withdraw(7000);

//             Console.WriteLine(s1);
//             Console.WriteLine(c1);

//             Console.WriteLine("\nInterest:");

//             Account.CalculateInterest(s1);
//             Account.CalculateInterest(c1);
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e.Message);
//         }
//     }
// }
