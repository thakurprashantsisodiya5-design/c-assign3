using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    static class ApplicationConfiguration
    {
        public static string ConnectionString = "Server= localhost; Database= COllegeDB;";
        public static string ApplicationName = "Student Management System!";
        public static string Version = "1.0";
        public static void DisplayConfiguration()
        {
            Console.WriteLine("Appliaction: "+ ApplicationName);
            Console.WriteLine("Version: "+ Version);
            Console.WriteLine("Connection: "+ ConnectionString);
        }
    }
}
class Program9
{
    static void run(string[] args)
    {
        ApplicationConfiguration.DisplayConfiguration();
    }
}