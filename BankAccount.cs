using Lab_Assignment3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment3
{
    class BankAccount
    {
        private string Accountnumber;
        private string Holdername;
        private double balance;

        public BankAccount(string Accountnumber, string Holdername, double balance)
        {
            this.Accountnumber = Accountnumber;
            this.Holdername = Holdername;
            this.balance = balance;
        }
        public void Deposite(double amount)
        {
            if(amount >0)
            {
                balance += amount;
                Console.WriteLine("Amount deposited Successfully!");
            }
        }
        public void Withdraw(double amount)
        {
            if(amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Amount withdraw Successfully");
            }
            else
            {
                Console.WriteLine("Insufficient Balance!");
            }
        }
        public void DisplayAccountDetails()
        {
            Console.WriteLine("\nAccount number :" + Accountnumber);
            Console.WriteLine("Holder Name : " + Holdername);
            Console.WriteLine("Account balance :" + balance);
        }
    }
}
class Program1
{
    static void run(string[] args)
    {
        BankAccount ba = new BankAccount("ACCX01013", "Devesh Singh", 5000.256);
        ba.Deposite(60000);
        ba.Withdraw(1205);
        ba.DisplayAccountDetails();
    }
}
