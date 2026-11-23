
// using System;

// class Student
// {
//     // Private instance variables
//     private int Prn_no;
//     private float Java, Csharp, Html, Total, Percentage;

//     // Parameterized constructor
//     public Student(int prn, float j, float c, float h)
//     {
//         Prn_no = prn;
//         Java = j;
//         Csharp = c;
//         Html = h;
//         Total = 0;
//         Percentage = 0;
//     }

//     // Calculate total
//     public void get_total()
//     {
//         Total = Java + Csharp + Html;
//     }

//     // Calculate percentage
//     public void get_percentage()
//     {
//         Percentage = Total / 3;
//     }

//     // Display student record
//     public string display()
//     {
//         return string.Format(
//             "PRN No = {0}\nTotal = {1}\nPercentage = {2}",
//             Prn_no, Total, Percentage
//         );
//     }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         // Creating two objects
//         Student s1 = new Student(101, 80, 90, 70);
//         Student s2 = new Student(102, 75, 85, 95);

//         // Calculating total and percentage
//         s1.get_total();
//         s1.get_percentage();

//         s2.get_total();
//         s2.get_percentage();

//         // Displaying records
//         Console.WriteLine("Student 1:");
//         Console.WriteLine(s1.display());

//         Console.WriteLine("\nStudent 2:");
//         Console.WriteLine(s2.display());

//         Console.ReadLine();
//     }
// }
