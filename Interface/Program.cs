using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interface
{
    /*
     * Can we improve multiple inheritance with a combination of one class and mulltiple interfaces?
     * Yes, but first we have to write class name then we have to write interface names
     * interface I1
     * {
     * }
     * interface I2
     * {
     * }
     * class dc: I1,I2
     * {
     * }
     * 
     * when we will go for Interface?
     * Whenever we want to implement all the behaviors in future derived classes we will go for interfaces
     * As well as to implement multiple in heritance we will go for interfaces
     */

    interface Iaccount
    {
        void Openaccount(double IntAmt);
        void withdraw(double Amt);
    }
    class CurrentAccount: Iaccount
    {
        int accNo;
        string accName;
        double bal;
        internal CurrentAccount(int accNo, string accName)
        {
            this.accNo = accNo;
            this.accName = accName;
        }
        public void Openaccount(double IntAmt)
        {
            this.bal = IntAmt;
            Console.WriteLine("your account is created sucessfully");
            Console.WriteLine("your account details are:");
            Console.WriteLine("AccountNumber: " + accNo);
            Console.WriteLine("Account holder Name: " + accName);
            Console.WriteLine("Account Balance: " + this.bal);
        }
        public void withdraw(double Amt)
        {
            if(this.bal >= Amt)
            {
                this.bal = this.bal - Amt;
                Console.WriteLine("your withdraw issucessful");
                Console.WriteLine("your remaining balance is: " + this.bal);
            }
            else
            {
                Console.WriteLine("Insuffient funds");
            }
        }
    }
    class SavingsAccount : Iaccount
    {
        int accno;
        string accname;
        double bal;
        internal SavingsAccount(int accno, string accname)
        {
            this.accno = accno;
            this.accname = accname;
        }
        public void Openaccount(double IntAmt)
        {
            if(IntAmt >= 1000)
            {
                this.bal = IntAmt;
                Console.WriteLine("your account is created sucessfully");
                Console.WriteLine("your account details are:");
                Console.WriteLine("AccontNumber: " + accno);
                Console.WriteLine("Account holder Name: " + accname);
                Console.WriteLine("Account Balace: " + this.bal);
            }
            else
            {
                Console.WriteLine("Minimum balance should be 1000 to open a saving account");
            }
        }
        public void withdraw(double Amt)
        {
            if(this.bal - Amt >= Amt)
            {
                this.bal = this.bal - Amt;
                Console.WriteLine("Your withdraw is sucessful");
                Console.WriteLine("Your remaining balance is: " + this.bal);
            }
            else
            {
                Console.WriteLine("Insuffient funds");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Iaccount cust1 = new CurrentAccount(101, "ram");
            cust1.Openaccount(1000);
            cust1.withdraw(500);
            Console.WriteLine();
            cust1 = new SavingsAccount(202, "ravi");
            cust1.Openaccount(40000);
            cust1.withdraw(1000);
        }
        /*
         * Interface : To define Interface we have to use interface keyword.
         * Interface look like a class but it has no implimentation.
         * An interface is a collection of abstract members by default.
         * Interface members are public and abstract by default.
         * we can't create the object of interface.
         * A class can implement multiple interfaces.
         * Syntax to define interface:
         * interface <interfacename>
         * {
         * abstract members;
         * }
         * Note: Interface name should be start with 'I' letter as a convention. 
         * ex: Iaccount, Istudent.
         * 
         * Interface members we should implement with in derived class without using override keyword.
         * Interface cannot contain constructors, destructors, fields.
         * we cannot implement a property or method in interface.
         * Interface cannot contain static members.
         * using interface we can implement multiple inheritance.
         * we cannot create an object for interface but we can create the reference variables for interfaces.
         */
    }
}
