using System;
using System.Collections.Generic;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Core.Entities;
using ATMSimulator.Core.Interfaces;

namespace ATMSimulator.Application.Services
{
    //ბალანსის ოპერაციები
    //Account-ის მეთოდს იძახებს და შემდეგ ინახავს ცვლილებას
    public class AccountService : IAccountService
    {
        private readonly IUserRepository userRepository;
        private readonly List<User> users;

        public AccountService(IUserRepository userRepository, List<User> users)
        {
            this.userRepository = userRepository;
            this.users = users;
        }

        public decimal GetBalance(ClientUser client)
        {
            return client.Account.Balance;
        }

        public bool Deposit(ClientUser client, decimal amount, out string error)
        {
            error = "";

            try
            {
                client.Account.Deposit(amount);
                userRepository.SaveUsers(users);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public bool Withdraw(ClientUser client, decimal amount, out string error)
        {
            error = "";

            try
            {
                client.Account.Withdraw(amount);
                userRepository.SaveUsers(users);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
