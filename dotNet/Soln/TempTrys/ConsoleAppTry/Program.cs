using System.Runtime.Intrinsics.Arm;

class Student
{
    string name;
    int age;

    Student(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    public static void Main()
{
        Student s = new Student("arav", 12);
        Console.WriteLine($"name{s.name},\t,Age:{s.age}");
}
}

