using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    public partial class Vehicle
    {
        public void start()
        {
            Console.WriteLine(VehicleName + "is Starting ");

        }
        public void Stop()
        {
            Console.WriteLine(VehicleName + "Has Stopped.");
        }
        public void DisplayDetails()
        {
            Console.WriteLine("Vehicle Number :" + VehicleNumber);
            Console.WriteLine("vehicle Name : " + VehicleName);
            Console.WriteLine("Speed :" + speed);
        }
    }
}
class Program5
{
    static void run(string[] args)
    {
        Vehicle veh = new Vehicle();
        veh.VehicleNumber = "UP87X4294";
        veh.VehicleName = " Bajaj";
        veh.speed = 80;

        veh.DisplayDetails();
        veh.start();
        veh.Stop();
    }
}
