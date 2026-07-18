using System;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Application.Validation;
using ATMSimulator.Core.Entities;

namespace ATMSimulator.ConsoleUI.Menus
{
    //კლიენტის მენიუ
    public class ClientMenu
    {
        private readonly IAccountService accountService;
        private readonly ILoanService loanService;

        public ClientMenu(IAccountService accountService, ILoanService loanService)
        {
            this.accountService = accountService;
            this.loanService = loanService;
        }

        public void Show(ClientUser client)
        {
            bool back = false;

            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("1.ბალანსის ნახვა");
                Console.WriteLine("2.თანხის შეტანა");
                Console.WriteLine("3.თანხის გატანა");
                Console.WriteLine("4.სესხის მოთხოვნა");
                Console.WriteLine("5.ჩემი სესხების ნახვა");
                Console.WriteLine("6.გასვლა");
                Console.Write("აირჩიეთ: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("ბალანსი: " + accountService.GetBalance(client));
                        break;
                    case "2":
                        HandleDeposit(client);
                        break;
                    case "3":
                        HandleWithdraw(client);
                        break;
                    case "4":
                        HandleLoanRequest(client);
                        break;
                    case "5":
                        ShowLoans(client);
                        break;
                    case "6":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("არასწორი არჩევანი");
                        break;
                }
            }
        }

        private void HandleDeposit(ClientUser client)
        {
            Console.Write("შეიყვანეთ თანხა: ");
            decimal amount;

            if (!InputValidator.IsValidAmount(Console.ReadLine(), out amount))
            {
                Console.WriteLine("არასწორი თანხა");
                return;
            }

            string error;
            if (accountService.Deposit(client, amount, out error))
                Console.WriteLine("თანხა შეტანილია. ბალანსი: " + client.Account.Balance);
            else
                Console.WriteLine(error);
        }

        private void HandleWithdraw(ClientUser client)
        {
            Console.Write("შეიყვანეთ თანხა: ");
            decimal amount;

            if (!InputValidator.IsValidAmount(Console.ReadLine(), out amount))
            {
                Console.WriteLine("არასწორი თანხა");
                return;
            }

            string error;
            if (accountService.Withdraw(client, amount, out error))
                Console.WriteLine("თანხა გატანილია. ბალანსი: " + client.Account.Balance);
            else
                Console.WriteLine(error);
        }

        private void HandleLoanRequest(ClientUser client)
        {
            Console.Write("შეიყვანეთ სესხის თანხა: ");
            decimal amount;

            if (!InputValidator.IsValidAmount(Console.ReadLine(), out amount))
            {
                Console.WriteLine("არასწორი თანხა");
                return;
            }

            string error;
            if (loanService.RequestLoan(client, amount, out error))
                Console.WriteLine("სესხის მოთხოვნა გაგზავნილია, სტატუსი: Pending");
            else
                Console.WriteLine(error);
        }

        private void ShowLoans(ClientUser client)
        {
            if (client.Loans.Count == 0)
            {
                Console.WriteLine("სესხის მოთხოვნები არ გაქვთ");
                return;
            }

            foreach (var loan in client.Loans)
                Console.WriteLine("ID: " + loan.Id + ", თანხა: " + loan.Amount + ", სტატუსი: " + loan.Status);
        }
    }
}
