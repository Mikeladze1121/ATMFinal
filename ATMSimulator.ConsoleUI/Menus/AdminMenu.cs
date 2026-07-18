using System;
using ATMSimulator.Application.Interfaces;

namespace ATMSimulator.ConsoleUI.Menus
{
    //ადმინის მენიუ 
    public class AdminMenu
    {
        private readonly ILoanService loanService;

        public AdminMenu(ILoanService loanService)
        {
            this.loanService = loanService;
        }

        public void Show()
        {
            bool back = false;

            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("1.მოლოდინში მყოფი სესხების ნახვა");
                Console.WriteLine("2.სესხის დამტკიცება");
                Console.WriteLine("3.სესხის უარყოფა");
                Console.WriteLine("4.გასვლა");
                Console.Write("აირჩიეთ: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowPendingLoans();
                        break;
                    case "2":
                        HandleDecision(approve: true);
                        break;
                    case "3":
                        HandleDecision(approve: false);
                        break;
                    case "4":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("არასწორი არჩევანი");
                        break;
                }
            }
        }

        private void ShowPendingLoans()
        {
            var pendingLoans = loanService.GetPendingLoans();

            if (pendingLoans.Count == 0)
            {
                Console.WriteLine("მოლოდინში მყოფი სესხები არ არის");
                return;
            }

            foreach (var loan in pendingLoans)
                Console.WriteLine("ID: " + loan.Id + ", კლიენტის ID: " + loan.ClientId + ", თანხა: " + loan.Amount);
        }

        private void HandleDecision(bool approve)
        {
            Console.Write("შეიყვანეთ სესხის ID: ");
            int loanId;

            if (!int.TryParse(Console.ReadLine(), out loanId))
            {
                Console.WriteLine("არასწორი ID");
                return;
            }

            string error;
            bool success = approve ? loanService.ApproveLoan(loanId, out error) : loanService.RejectLoan(loanId, out error);

            if (success)
                Console.WriteLine(approve ? "სესხი დამტკიცებულია" : "სესხი უარყოფილია");
            else
                Console.WriteLine(error);
        }
    }
}
