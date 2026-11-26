using CL_lib_demo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAuseLibFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyMathLibdemo myMathLibDemo = new MyMathLibdemo();
            Console.WriteLine(myMathLibDemo.sqr(10));
        }
    }
}
