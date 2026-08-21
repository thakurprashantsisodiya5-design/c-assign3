using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    abstract class Notification
    {
        public abstract void SendNotification();
    }
    class EmailNotification : Notification
    {
        public override void SendNotification()
        {
            Console.WriteLine("Email Notification sent!");
        }
    }
    sealed class UrgentEmailNotification : EmailNotification
    {
        public override void SendNotification()
        {
            Console.WriteLine("Urgent email Notification  sent:");
        }
    }
}
class Program10
{
    static void Main(string[] args)
    {
        Notification noti = new EmailNotification();
        noti.SendNotification();
        UrgentEmailNotification urgent = new UrgentEmailNotification();
        urgent.SendNotification();
    }
}
