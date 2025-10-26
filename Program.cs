using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRexampleOfDotNet
{
    internal class Program
    {
        public class BankAccount
        {
            public int AccountNumber { get;private set; }
            public double Balance {  get;private set; }
            public List<string> Transection = new List<string>();
            public BankAccount(int accountNumber)
            {
                AccountNumber= accountNumber;
            }
            public void Deposit(double amount)
            {
                Balance += amount;
                Transection.Add($"New Balance : {Balance}");
                Console.WriteLine($"New Balance : {Balance}");
            }
            public void Withdraw(double amount)
            {
                Balance -= amount;
                Transection.Add($"New Balance : {Balance}");
                Console.WriteLine($"New Balance : {Balance}");
            }


        }
       
        public class PrintStatement
        {
            public void Print(BankAccount account) {
                Console.WriteLine($"Transection Of Account :{account.AccountNumber}");
                foreach(var stat in account.Transection)
                {
                    Console.WriteLine(stat);
                }
            }
        }
        public class Run
        {
            public void RunApp()
            {
                Console.WriteLine("Enter Account Number");
                int input = int.Parse(Console.ReadLine());
                bool indicator = true;
                while (indicator)
                {
                    
                    BankAccount BA = new BankAccount(input);
                    Console.WriteLine("Press 1 to Deposit");
                    Console.WriteLine("Press 2 to Withdraw");
                    Console.WriteLine("Press 3 to Statement");
                    Console.WriteLine("Press 4 to exit program");
                    int choice = int.Parse(Console.ReadLine());
                    if (choice == 1)
                    {
                        Console.WriteLine("Enter Amount To Deposit.");
                        int amount = int.Parse(Console.ReadLine());
                        BA.Deposit(amount);
                    }
                    else if (choice == 2)
                    {
                        Console.WriteLine("Enter Amount To Withdraw.");
                        int amount = int.Parse(Console.ReadLine());
                        BA.Withdraw(amount);
                    }
                    else if (choice == 3)
                    {

                        PrintStatement PS = new PrintStatement();
                        PS.Print(BA);
                    }
                    else if (choice == 4)
                    {

                        indicator = false;
                    }

                    else
                        Console.WriteLine("Invalid Input");

                }
            }
        }

        static void Main(string[] args)
        {
            Run run = new Run();
            run.RunApp();
        }
    }
}
