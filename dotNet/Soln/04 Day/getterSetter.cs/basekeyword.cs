namespace getterSetter.cs;

public class basekeyword
{
    public class Program
{
    public static void Main(string[] args)
    {
        SavingAccount s = new SavingAccount(1, "BOdyGuard", 10000);

        s.withdraw(2000);

        Console.WriteLine(s);
    }
}
}

public class Account
{
    public int Id;
    public string Name { get; set; }
    public double Balance { get; set; }

    public Account(int id, string name, double balance)
    {
        Id = id;
        Name = name;
        Balance = balance;
    }

    public override string ToString()
    {
        return $"Id={Id}, Name={Name}, Balance={Balance}";
    }

    public void deposit(double amount)
    {
        Balance += amount;
    }
}

public class SavingAccount : Account
{
    const int minbal = 1000;

    public SavingAccount(int id, string name, double balance)
        : base(id, name, balance)
    {
    }

    public void withdraw(double amount)
    {
        if (Balance - amount >= minbal)
        {
            Balance -= amount;
        }
        else
        {
            throw new Exception("Minimum balance must be maintained");
        }
    }
}

public class currentAccount : Account
{
    public currentAccount(int id, string name, double balance)
        : base(id, name, balance)
    {
    }

    public void withdraw(double amount)
    {
        Balance -= amount;
    }
}