// namespace DayLec;

// public abstract class AbstAccount
// {
//     readonly int id;
//     string name;
//     double balance;
//     static double int_rate = 0.07;
//     static int counter;

//     public abstract void withdraw(double amt);

//     public override string ToString()
//     {
//         return $"balance is{this.Balance}";
//     }


//     public AbstAccount(string name,double balance)
//     {
//         this.id = ++counter;
//         this.name = name;
//         this.Balance=balance;
//     }

//     public void deposit(double amt)
//     {
//         Balance +=amt;
//     }

//     protected double Balance
//     {
//         get
//         {
//             return balance;
//         }
//         set
//         {
//             balance=value;
//         }
//     }
// }

// class SavingAcc : AbstAccount
// {
//     const double minbal= 1000;
//     public override void  withdraw(double amt)
//     {
//         if(Balance-amt>1000)
//         Balance -= amt;
//         else
//         {
//             throw new Exception("min balance must be kept");
//         }
//     }

//     public SavingAcc(string name,double balance) : base(name , balance)
//     {
        
//     }
// }

// class CurrentAcc : AbstAccount
// {
//     public override void withdraw(double amt)
//     {
//         Balance-=amt;
//     }

//     public CurrentAcc(string name,double balance) : base(name , balance)
//     {
        
//     }
// }

// class Mymain
// {
//     public static void Main(string[] args)
//     {
//         AbstAccount[] arr = new AbstAccount[2];
//         arr[0] = new SavingAcc("s1", 7000.2);
//         arr[1] = new CurrentAcc("salhk", 10000);
        
//         arr[0].withdraw(6000);
//         arr[1].withdraw(11000);

//        Console.WriteLine(arr[0]);
//        Console.WriteLine(arr[1]);
//     }
// }
