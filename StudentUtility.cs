using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    class StudentUtility
    {
        public static double CalculatePercentage(double gainMarks, double totalmarks)
        {
            return (gainMarks / totalmarks) * 100;
        }
        public static string CalculateGrade(double percentage)
        {
            if(percentage >= 90 && percentage <= 100)
            {
                return "A";
            }
            else if(percentage >= 80 && percentage <= 89)
            {
                return "B";
            }
            else if(percentage >= 70 && percentage <= 79)
            {
                return "C";
            }
            else if(percentage >= 60 && percentage >= 69)
            {
                return " D";
            }
            else
            {
                return "Fail";
            }
        }
        public static double Attendence_Percent(int presentdays, int totaldays)
        {
            return ((double) presentdays / totaldays) * 100;
        }

    }
}
class Program
{
    static void run(string[] args)
    {
        double percentage = StudentUtility.CalculatePercentage(456, 600);
        string grade = StudentUtility.CalculateGrade(84);
        double attendence = StudentUtility.Attendence_Percent(450, 637);

        Console.WriteLine("Percentage " + percentage + "%");
        Console.WriteLine("Grade " + grade);
        Console.WriteLine("Attendence percentage is " + attendence + "%");
        
    }
}
