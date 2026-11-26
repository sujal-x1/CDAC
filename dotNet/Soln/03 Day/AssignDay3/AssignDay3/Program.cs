
using System;

class Employee
{
    int id;
    string name;
    double salary;
    double netsalary;
    string lastname;
    string midname;

    static int counter;
    const int max_capacity = 3;
    static readonly double tds = 0.1;

    // Master constructor
    public Employee(int id, string name, double salary,
                    string last, string midname = "unknown")
    {
        if (counter < max_capacity)
        {
            if (salary >= 10000)
            {
                if (name.Length >= 3)
                {
                    this.id = ++counter;
                    this.name = name;
                    this.salary = salary;
                    this.lastname = last;
                    this.midname = midname;
                }
                else
                {
                    throw new Exception("Firstname must contain at least 3 characters");
                }
            }
            else
            {
                throw new Exception("Invalid salary");
            }
        }
        else
        {
            throw new Exception("Maximum employee capacity reached");
        }
    }

    // Static constructor
    static Employee()
    {
        Console.WriteLine("THE Great Sujal Patil's World Bank");
    }

    // Default constructor
    public Employee() : this(0, "unknown", 10000, "unknown", "unknown")
    {
    }

    // Parameterized constructor
    public Employee(string firstname, string lastname, int salary)
        : this(0, firstname, salary, lastname, "unknown")
    {
    }

    // Calculate net salary method
    public void calculatesalary()
    {
        netsalary = salary - (salary * tds);

        Console.WriteLine("Net Salary: " + netsalary);
    }

    // Display method
    public static void disp(Employee e)
    {
        Console.WriteLine(
            "ID: " + e.id +
            " Firstname: " + e.name +
            " Lastname: " + e.lastname +
            " Net Salary: " + e.netsalary
        );
    }

    // View bonus method
    public void viewbonus()
    {
        double bonus = salary * 0.05;

        Console.WriteLine("Bonus: " + bonus);
    }

    public static void Main(string[] args)
    {
        Employee e = new Employee(0, "adi", 80000, "trippy");

        Employee e1 = new Employee("giovani", "ketchum", 100000);

        Employee e2 = new Employee("hiko", "nakamura", 12122);

        e.calculatesalary();
        e1.calculatesalary();
        e2.calculatesalary();

        disp(e);
        disp(e1);
        disp(e2);

        e.viewbonus();
    }
}
