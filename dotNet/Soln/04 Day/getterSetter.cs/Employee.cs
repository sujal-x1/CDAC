
// namespace getterSetter.cs;

// public class Employee
// {
//      string? name;
//      double? salary;

//     static int countObj;

//     public Employee(string name, double salary)
//     {
       
//         if (countObj >= 2)
//         {
//             throw new Exception("Maximum 2 employees allowed");
//         }

//         Name = name;
//         Salary = salary;
//         countObj++;
//     }

//     public string? Name
//     {
//         get
//         {
//             return name;
//         }
//         set
//         {
//             if (value?.Length < 3 || value?.Length > 15)
//             {
//                 throw new Exception("Name must be between 3 and 15 characters");
//             }

//             name = value;
//         }
//     }

//     public double? Salary
//     {
//         get
//         {
//             return salary;
//         }
//         set
//         {
//             if (value < 50000)
//             {
//                 throw new Exception("Salary must be at least 50000");
//             }

//             salary = value;
//         }
//     }

//     public void disp()
//     {
//         Console.WriteLine($"Name: {Name}, Salary: {Salary}");
//     }

    
//     public static void Main(string[] args)
//     {
//         try
//         {
//             Employee e = new Employee("jj", 233343);
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine(ex.Message);
//         }

//         Employee e1 = new Employee("hijack", 50000);

//         e1.Salary = 60000;

//         e1.disp();

//         Employee e2 = new Employee("Rahul", 70000);

//         e2.disp();

//         try{
//         Employee e3 = new Employee("jiko", 7978789);
//         e3.disp();
//         }
//         catch (Exception e)
//         {
//            Console.WriteLine(e.Message);
//         }

//         try{
//         e2.Name = null;
//         Console.WriteLine(e2.name);
//         }
//         catch (Exception e)
//         {
//             Console.WriteLine(e.Message);
//         }
//     }
// }
