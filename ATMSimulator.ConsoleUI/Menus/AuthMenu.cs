using System;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Core.Entities;

namespace ATMSimulator.ConsoleUI.Menus
{
    //რეგისტრაცია/ავტორიზაცია
    public class AuthMenu
    {
        private readonly IAuthService authService;

        public AuthMenu(IAuthService authService)
        {
            this.authService = authService;
        }

        private void RegisterFlow()
        {
            Console.Write("მომხმარებლის სახელი: ");
            string username = Console.ReadLine();

            Console.Write("პაროლი: ");
            string password = Console.ReadLine();

            string error;
            if (authService.Register(username, password, out error))
                Console.WriteLine("რეგისტრაცია წარმატებულია");
            else
                Console.WriteLine(error);
        }

        public User LoginFlow()
        {
            Console.Write("მომხმარებლის სახელი: ");
            string username = Console.ReadLine();

            Console.Write("პაროლი: ");
            string password = Console.ReadLine();

            string error;
            User user = authService.Login(username, password, out error);

            if (user == null)
                Console.WriteLine(error);

            return user;
        }

        public User Show()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1.რეგისტრაცია");
                Console.WriteLine("2.ავტორიზაცია");
                Console.WriteLine("3.გამოსვლა");
                Console.Write("აირჩიეთ: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    RegisterFlow();
                }
                else if (choice == "2")
                {
                    User user = LoginFlow();
                    if (user != null)
                        return user;
                }
                else if (choice == "3")
                {
                    return null;
                }
                else
                {
                    Console.WriteLine("არასწორი არჩევანი");
                }
            }
        }
    }
}
