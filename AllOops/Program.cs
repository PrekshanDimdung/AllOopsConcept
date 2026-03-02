//All Oops Concept in one program 
using System;

class Program
{
    public class Bank
    {
        private double Balance = 0; //Encapsulation: Balance is private and can only be accessed through methods
        public void Deposit() //Abstraction: Deposit method abstracts the details of how the balance is updated
        {
            Console.Write("Enter the balance you want to deposit: ");
            double DepositedBalance;
            while (!double.TryParse(Console.ReadLine(), out DepositedBalance) || DepositedBalance <= 0)
            {
                Console.Write("Invalid input. Please enter a valid amount: ");
            }
           Balance += DepositedBalance;
            Console.Write($"Deposited Balance : {DepositedBalance} \nNew Blalance : {Balance}");
            Console.WriteLine();
            Console.Write("You want to deposit more (YES or NO): ");
            string choice;
            while (true)
            {
                choice = Console.ReadLine().ToUpper();

                if (choice == "YES" || choice == "NO")
                    break;

                Console.Write("Please type (YES or NO): ");
            }

            if (choice == "YES")
            {
                Deposit();
            }
            else
            {
                Console.WriteLine("Thankyou for using our service");
            }
        }
    }
    static void Main(string[] args)
    {
        Bank BankAccesss = new Bank(); //Object Creation: Creating an instance of the Bank class to access its methods
        BankAccesss.Deposit(); //Polymorphism: The Deposit method can be called on the Bank object, and it can be overridden in derived classes if needed
    }
}