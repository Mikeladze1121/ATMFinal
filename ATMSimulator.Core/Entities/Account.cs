using System;

namespace ATMSimulator.Core.Entities
{
    //ანგარიშის ბალანსი დაცულია
    //ცვლილება მხოლოდ Deposit და Withdraw მეთოდებით ხდება
    public class Account
    {
        private decimal balance;

        public decimal Balance
        {
            get { return balance; }
        }

        public Account(decimal initialBalance)
        {
            if (initialBalance < 0)
                initialBalance = 0;

            balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("თანხა უნდა იყოს დადებითი რიცხვი");

            balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("თანხა უნდა იყოს დადებითი რიცხვი");

            if (amount > balance)
                throw new InvalidOperationException("არასაკმარისი ბალანსი");

            balance -= amount;
        }
    }
}
