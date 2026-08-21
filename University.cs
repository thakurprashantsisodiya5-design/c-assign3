using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    class University
    {
        public class Department
        {
            public string Departmentname { get; set; }
            public string HODname { get; set; }
            public int No_facultymembers { get; set; }

            public void DisplayDetails()
            {
                Console.WriteLine("Department: "+ Departmentname);
                Console.WriteLine("Hod Name :"+HODname);
                Console.WriteLine("Faculty Members :"+ No_facultymembers);
            }
        }
    }
}
class program8
{
    static void run(string[] args)
    {
        University.Department department = new University.Department();
        department.Departmentname = "Master of Computer Application!";
        department.HODname = "Rohit Agrawal Sir";
        department.No_facultymembers = 15;

        department.DisplayDetails();
    }
}
