// Create enum dep having value [MKT=1 , ADV=2,ADMN=3]
// Create a class Employee with instance member id, name , salary and enum dept d.
// Create 5 object of class Employee and put them into different department.
// Write a  sataic method which will display department wise total salary paid

enum dep
{
    MKT = 1,
    ADV = 2,
    ADMN =3
}

class Employee
{
    int id;
    string name;
    double salary;
    dep deptD;

    Employee(int id , string name,double salary, dep deptD)
    {
        this.id = id;
        this.name = name;
        this.salary = salary;
        this.deptD = deptD;
        
    }

    //static method 
    static void dispDeptTotal(Employee []arr)
    {
        float Tmkt = 0; float Tadv = 0; float Tadmn = 0;
        
        for (int i = 0; i < arr.Length;i++)
        {
            if (arr[i].deptD == dep.MKT)
            {
                Tmkt += (float)arr[i].salary; 
            }
            else if (arr[i].deptD == dep.ADV)
            {
                Tadv += (float)arr[i].salary; 
            }
            if (arr[i].deptD == dep.ADMN)
            {
                Tadmn += (float)arr[i].salary; 
            }

        }
        Console.WriteLine($"mkt dept total is {Tmkt}\n adv dept total is {Tadv}\n admn dept total is {Tadmn}");

    }


    public static void Main(String[] args)
    {
        Employee e1=new Employee(1,"arav",1999,dep.MKT);
        Employee e2=new Employee(2,"brav",2999,dep.MKT);
        Employee e3=new Employee(3,"crav",3999,dep.ADMN);
        Employee e4=new Employee(4,"drav",4999,dep.ADMN);
        Employee e5=new Employee(5,"erav",5999,dep.ADV);
        Employee e6=new Employee(6,"frav",6999,dep.ADV);
        
        Employee[] arre = new Employee[6];
        arre[0]=e1;
        arre[1]=e2;
        arre[2]=e3;
        arre[3]=e4;
        arre[4]=e5;
        arre[5]=e6;
        
        dispDeptTotal(arre);
    }
}
