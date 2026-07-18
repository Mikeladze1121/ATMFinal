using System;
using System.Text;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Application.Services;
using ATMSimulator.ConsoleUI.Menus;
using ATMSimulator.Core.Entities;
using ATMSimulator.Core.Interfaces;
using ATMSimulator.DataAccess;

namespace ATMSimulator.ConsoleUI
{
    class Program
    {
        
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            //ეს ერთადერთი ადგილია სადაც ვიცით,რომ Repository ფაილშია და ჰეშირება BCrypt-ია
            IUserRepository userRepository = new FileUserRepository("Users.txt", "Loans.txt");
            IPasswordHasher passwordHasher = new BCryptPasswordHasher();

            AuthService authService = new AuthService(userRepository, passwordHasher);
            IAccountService accountService = new AccountService(userRepository, authService.Users);
            ILoanService loanService = new LoanService(userRepository, authService.Users);

            AuthMenu authMenu = new AuthMenu(authService);
            ClientMenu clientMenu = new ClientMenu(accountService, loanService);
            AdminMenu adminMenu = new AdminMenu(loanService);

            RunApplication(authMenu, clientMenu, adminMenu);
        }

        private static void RunApplication(AuthMenu authMenu, ClientMenu clientMenu, AdminMenu adminMenu)
        {
            while (true)
            {
                User user = authMenu.Show();

                if (user == null)
                    return;

                if (user is ClientUser client)
                    clientMenu.Show(client);
                else
                    adminMenu.Show();
            }
        }
    }
}
