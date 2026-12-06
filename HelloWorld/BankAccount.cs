using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HelloWorld
{
    class BankAccount
    {
        //Create a class BankAccount with:
        //AccountNumber
        //AccountHolderName
        //Balance
        //Requirements:
        //Create a method Deposit() to deposit money.
        //Create a method Withdraw() to withdraw money.
        //Create a method DisplayBalance() to display the current balance.
        //Create two bank account objects and perform transactions.
        public int accNO;
        public string accHolderName;
        public float Balance = 0;

        public void Deposit(int no,string name,float amt)
        {
            this.accNO = no;
            this.accHolderName = name;
            this.Balance = Balance + amt;
            Console.WriteLine("Balance Amount : "+Balance);
        }
            public void Withdraw(float debit)
        {
            Balance = Balance - debit;
            Console.WriteLine("Amount After Withdrawal : "+Balance);
        }
            public void DisplayBalance()
        {
            Console.WriteLine("Current Balance = "+Balance);
        }

    }
}
