// using System;

// delegate long delWithdraw(int a, long bal, string name);

// abstract class Account
// {
//     static int counter;
//     int id;
//     protected const int minbal = 1000;

//     public string Name { get; set; }
//     public long Balance { get; set; }

//     public abstract long withdraw(long amt);

//     public event delWithdraw?  OnWithdraw;

//     public void DoWithdraw(int a, long bal, string name)
//     {
//         OnWithdraw?.Invoke(a, bal, name);
//     }

//     protected Account(string name, long balance)
//     {
//         this.id = ++counter;
//         Name = name;
//         Balance = balance;
//     }
// }

// class CurrentAccount : Account
// {
//     public override long withdraw(long amt)
//     {
//         try
//         {
//             Balance -= amt;
//             DoWithdraw((int)amt, Balance, Name);
//             return Balance;
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Current Account Error: " + ex.Message);
//             return Balance;
//         }
//     }

//     public CurrentAccount(string name, long balance)
//         : base(name, balance)
//     {
//     }
// }

// class SavingsAccount : Account
// {
//     public override long withdraw(long amt)
//     {
//         try
//         {
//             if (Balance - amt >= minbal)
//             {
//                 Balance -= amt;
//                 DoWithdraw((int)amt, Balance, Name);
//                 return Balance;
//             }
//             else
//             {
//                 throw new Exception(
//                     "Cannot have less balance than minimum balance in savings account");
//             }
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("Savings Account Error: " + ex.Message);
//             return Balance;
//         }
//     }

//     public SavingsAccount(string name, long balance)
//         : base(name, balance)
//     {
//     }
// }

// //======================= My Main =========================

// class Customer
// {
//     public static void Main(string[] args)
//     {
//         Account[] arr = new Account[3];

//         Message m = new Message();

//         arr[0] = new SavingsAccount("nandu", 324234);
//         arr[1] = new CurrentAccount("Currey", 23000);
//         arr[2] = new SavingsAccount("SpenditJi", 42121);

//         for (int i = 0; i < arr.Length; i++)
//         {
//             arr[i].OnWithdraw += m.email;
//             arr[i].OnWithdraw += m.mobile;
//         }

//         arr[0].withdraw(20000);
//         arr[1].withdraw(2112);
//         arr[2].withdraw(42121);
//     }
// }

// //========================================================

// class Message
// {
//     public long email(int a, long Balance, string name)
//     {
//         Console.WriteLine(
//             "E-mail : Amount withdrawn : {0} new bal={1} name={2}",
//             a, Balance, name);

//         return 0;
//     }

//     public long mobile(int a, long Balance, string name)
//     {
//         Console.WriteLine(
//             "Mobile : Amount withdrawn : {0} new bal={1} name={2}",
//             a, Balance, name);

//         return 0;
//     }
// }
