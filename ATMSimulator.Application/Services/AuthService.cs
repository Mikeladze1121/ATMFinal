using System;
using System.Collections.Generic;
using System.Linq;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Application.Validation;
using ATMSimulator.Core.Entities;
using ATMSimulator.Core.Interfaces;

namespace ATMSimulator.Application.Services
{
    //რეგისტრაცია/ავტორიზაცია
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IPasswordHasher passwordHasher;
        private readonly List<User> users;

        public List<User> Users
        {
            get { return users; }
        }

        public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            this.userRepository = userRepository;
            this.passwordHasher = passwordHasher;
            users = userRepository.LoadUsers();

            EnsureDefaultAdminExists();
        }

        public bool Register(string username, string password, out string error)
        {
            error = "";

            if (!InputValidator.IsValidUsername(username, out error))
                return false;

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                error = "მომხმარებელი ამ სახელით უკვე არსებობს";
                return false;
            }

            if (!InputValidator.IsValidPassword(password, out error))
                return false;

            int id = userRepository.GetNextUserId(users);
            string hash = passwordHasher.Hash(password);
            var client = new ClientUser(id, username, hash, new Account(0), new List<LoanRequest>());

            users.Add(client);
            userRepository.SaveUsers(users);
            return true;
        }

        public User Login(string username, string password, out string error)
        {
            error = "";
            var user = users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null || !passwordHasher.Verify(password, user.PasswordHash))
            {
                error = "მომხმარებელი არ არსებობს ან პაროლი არასწორია";
                return null;
            }

            return user;
        }

        private void EnsureDefaultAdminExists()
        {
            bool adminExists = users.Any(u => u.Role == UserRole.Admin);

            if (adminExists)
                return;

            int id = userRepository.GetNextUserId(users);
            string hash = passwordHasher.Hash("admin123");
            var admin = new AdminUser(id, "admin", hash);

            users.Add(admin);
            userRepository.SaveUsers(users);
        }
    }
}
