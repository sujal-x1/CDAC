
using System;

namespace AssignDay2
{
    public class Employee8
    {
        private int id;
        private string name;
        private int salary;

        // Parameterized constructor
        public Employee8(int id, string name, int salary)
        {
            SetId(id);
            SetName(name);
            SetSalary(salary);
        }

        // Setter for ID
        public void SetId(int id)
        {
            this.id = id;
        }

        // Getter for ID
        public int GetId()
        {
            return id;
        }

        // Setter for Name with validation
        public void SetName(string name)
        {
            if (name != null && name.Length >= 3)
            {
                this.name = name;
            }
            else
            {
                Console.WriteLine("Name must contain at least 3 characters.");
            }
        }

        // Getter for Name
        public string GetName()
        {
            return name;
        }

        // Setter for Salary
        public void SetSalary(int salary)
        {
            this.salary = salary;
        }

        // Getter for Salary
        public int GetSalary()
        {
            return salary;
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            // Creating three objects
            Employee8 e1 = new Employee8(1, "Rahul", 30000);
            Employee8 e2 = new Employee8(2, "Amit", 40000);
            Employee8 e3 = new Employee8(3, "Rajesh", 50000);

            // Printing employee details
            Console.WriteLine("Before updating:");

            Display(e1);
            Display(e2);
            Display(e3);

            // Updating employee name using setter
            e2.SetName("Akash");

            Console.WriteLine("\nAfter updating:");

            Display(e2);
        }

        // Getter methods used to display employee details
        public static void Display(Employee8 e)
        {
            Console.WriteLine("ID: " + e.GetId());
            Console.WriteLine("Name: " + e.GetName());
            Console.WriteLine("Salary: " + e.GetSalary());
            Console.WriteLine("----------------");
        }
    }
}
