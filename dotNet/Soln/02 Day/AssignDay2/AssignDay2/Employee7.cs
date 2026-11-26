
// using System;

// namespace AssignDay2
// {
//     public class Employee7
//     {
//         // Instance variables
//         int Id;
//         string name;
//         int salary;

//         // Static constructor
//         static Employee7()
//         {
//             Console.WriteLine("Company Name: TCS");
//         }

//         // Parameterized constructor
//         public Employee7(int Id, string name, int salary)
//         {
//             this.Id = Id;
//             this.name = name;
//             this.salary = salary;
//         }

//         // ToString method
//         public override string ToString()
//         {
//             return $"Id={Id} Salary={salary}";
//         }

//         public static void Main(string[] args)
//         {
//             Employee7 e1 = new Employee7(1, "Rahul", 30000);
//             Employee7 e2 = new Employee7(2, "Amit", 40000);

//             Console.WriteLine(e1);
//             Console.WriteLine(e2);
//         }
//     }
// }
