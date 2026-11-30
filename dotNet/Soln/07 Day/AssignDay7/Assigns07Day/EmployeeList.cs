namespace Assigns07Day;
using System.Collections.Generic;


public class Employee
{
    string? Name { get; set; }
    static int counter;
    readonly int  ID;
    int Salary { get; set; }
    
    Employee(string name, int salary)
    {
        this.Name = name;
        this.Salary = salary;
        this.ID=++counter;
    }





public static void Main(string[] args)
{
    IEnumerable<Employee> emplist = new List<Employee>()
{
    new Employee("Raj", 50000),
    new Employee("Mona", 30000),
    new Employee("Ravi", 70000)
};

    foreach (Employee emp in emplist)
    {
            Console.WriteLine(emp.Name);
    }
   
    
    var filter = emplist.Where(e => e.Salary > 30000);
    
    foreach (Employee e in filter)
    {
            Console.WriteLine(e.Name+" "+ e.Salary);
    }

    //finding employee by id 
    var Findit = emplist.FirstOrDefault(e => e.Name == "Mona");
    if (Findit != null)
        {
            Console.WriteLine(Findit.Name);
    }

    //get names of emp where salary > 30000
    var greaterSalary = emplist.Where(e => e.Salary > 30000).Select(e => e.Name);
    foreach (string name in greaterSalary)
        {
            Console.WriteLine(name);
    }
        {
            
    }
}

}