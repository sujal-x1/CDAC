
using System;

public class Account
{
    int id;
    string firstname;
    string lastname;
    string middlename;
    double balance;

    static int object_count = 0;
    const double interest_rate = 0.07;

    static Account()
    {
        Console.WriteLine("Welcome to ABC Bank");
    }

    // MASTER CONSTRUCTOR
    public Account(int id, string firstname, string lastname,
                   string middlename, double balance)
    {
        if (object_count >= 3)
            throw new Exception("No more objects for you my friend");

        if (firstname.Length < 3)
            throw new Exception("Firstname cannot be less than 3 characters");

        if (balance <= 0)
            throw new Exception("Opening balance must be greater than zero");

        this.id = ++object_count;
        this.firstname = firstname;
        this.lastname = lastname;
        this.middlename = middlename;
        this.balance = balance;
    }

    // CONSTRUCTOR 1
    public Account() : this(0, "Unknown", "Unknown", "Unknown", 100)
    {
    }
    

    // CONSTRUCTOR 2
    public Account(string firstname, double balance)
        : this(0, firstname, "", "", balance)
    {
    }

    // CONSTRUCTOR 3
    public Account(string firstname, string lastname,
                   string middlename, double balance)
        : this(0, firstname, lastname, middlename, balance)
    {
    }

    public void deposit(double amt)
    {
        if (amt > 0)
            balance += amt;
    }

    public void withdraw(double amt)
    {
        if (amt > 0 && amt <= balance)
            balance -= amt;
    }

    public static double payint(Account obj)
    {
        double interest_amount = obj.balance * interest_rate;
        obj.balance += interest_amount;
        return interest_amount;
    }

    public void display()
    {
        Console.WriteLine($"ID={id}, Name={firstname} {middlename} {lastname} and balance is {balance}");
    }

    public static void Main(string[] args)
    {
        Account a = new Account("arjun", "patel", "aru", 8000);
        Account a1 = new Account("rahul", "sharma", "raj", 10000);
        Account a2 = new Account("amit", "verma", "kumar", 12000);

        a.deposit(1000);
        a1.withdraw(2000);

        Console.WriteLine("Interest: " + payint(a));
        Console.WriteLine("Interest: " + payint(a1));
        Console.WriteLine("Interest: " + payint(a2));

        a.display();
        a1.display();
        a2.display();

        Console.ReadLine();
    }
}
