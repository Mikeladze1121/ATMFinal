using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ATMSimulator.Core.Entities;
using ATMSimulator.Core.Interfaces;

namespace ATMSimulator.DataAccess
{
    //მონაცემები ორ ცალკე ფაილში ინახება
    //Users.txt -> ID|Username|PasswordHash|Role|Balance
    //Loans.txt -> LoanId|ClientId|Amount|Status
    public class FileUserRepository : IUserRepository
    {
        private readonly string usersFilePath;
        private readonly string loansFilePath;

        public FileUserRepository(string usersFilePath, string loansFilePath)
        {
            this.usersFilePath = usersFilePath;
            this.loansFilePath = loansFilePath;
        }

        public List<User> LoadUsers()
        {
            var users = LoadUsersOnly();
            var loans = LoadLoansOnly();

            foreach (var loan in loans)
            {
                var client = users.OfType<ClientUser>().FirstOrDefault(c => c.Id == loan.ClientId);
                if (client != null)
                    client.Loans.Add(loan);
            }

            return users;
        }

        public void SaveUsers(List<User> users)
        {
            SaveUsersOnly(users);
            SaveLoansOnly(users);
        }

        public int GetNextUserId(List<User> users)
        {
            if (users.Count == 0)
                return 1001;

            return users.Max(u => u.Id) + 1;
        }

        public int GetNextLoanId(List<User> users)
        {
            var allLoans = users.OfType<ClientUser>().SelectMany(c => c.Loans).ToList();

            if (allLoans.Count == 0)
                return 1;

            return allLoans.Max(l => l.Id) + 1;
        }

        private List<User> LoadUsersOnly()
        {
            var users = new List<User>();

            if (!File.Exists(usersFilePath))
                return users;

            try
            {
                var lines = File.ReadAllLines(usersFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!char.IsDigit(line.Trim()[0]))
                        continue;

                    var user = ParseUserLine(line);
                    if (user != null)
                        users.Add(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("მომხმარებლების ფაილის წაკითხვის შეცდომა: " + ex.Message);
            }

            return users;
        }

        private List<LoanRequest> LoadLoansOnly()
        {
            var loans = new List<LoanRequest>();

            if (!File.Exists(loansFilePath))
                return loans;

            try
            {
                var lines = File.ReadAllLines(loansFilePath);

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    if (!char.IsDigit(line.Trim()[0]))
                        continue;

                    var loan = ParseLoanLine(line);
                    if (loan != null)
                        loans.Add(loan);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("სესხების ფაილის წაკითხვის შეცდომა: " + ex.Message);
            }

            return loans;
        }

        private void SaveUsersOnly(List<User> users)
        {
            try
            {
                var lines = new List<string>();
                lines.Add("ID|Username|PasswordHash|Role|Balance");

                foreach (var user in users)
                    lines.Add(FormatUserLine(user));

                File.WriteAllLines(usersFilePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine("მომხმარებლების ფაილში ჩაწერის შეცდომა: " + ex.Message);
            }
        }

        private void SaveLoansOnly(List<User> users)
        {
            try
            {
                var lines = new List<string>();
                lines.Add("LoanId|ClientId|Amount|Status");

                var allLoans = users.OfType<ClientUser>().SelectMany(c => c.Loans);

                foreach (var loan in allLoans)
                    lines.Add(loan.Id + "|" + loan.ClientId + "|" + loan.Amount + "|" + loan.Status);

                File.WriteAllLines(loansFilePath, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine("სესხების ფაილში ჩაწერის შეცდომა: " + ex.Message);
            }
        }

        private string FormatUserLine(User user)
        {
            if (user is ClientUser client)
                return client.Id + "|" + client.Username + "|" + client.PasswordHash + "|" + UserRole.Client + "|" + client.Account.Balance;

            return user.Id + "|" + user.Username + "|" + user.PasswordHash + "|" + UserRole.Admin + "|0";
        }

        private User ParseUserLine(string line)
        {
            try
            {
                var parts = line.Split('|');
                if (parts.Length < 5)
                    return null;

                int id = int.Parse(parts[0].Trim());
                string username = parts[1].Trim();
                string passwordHash = parts[2].Trim();
                string roleText = parts[3].Trim();
                decimal balance = decimal.Parse(parts[4].Trim());

                if (roleText == "Admin")
                    return new AdminUser(id, username, passwordHash);

                return new ClientUser(id, username, passwordHash, new Account(balance), new List<LoanRequest>());
            }
            catch (Exception ex)
            {
                Console.WriteLine("მომხმარებლის დამუშავების შეცდომა: " + ex.Message);
                return null;
            }
        }

        private LoanRequest ParseLoanLine(string line)
        {
            try
            {
                var parts = line.Split('|');
                if (parts.Length < 4)
                    return null;

                int loanId = int.Parse(parts[0].Trim());
                int clientId = int.Parse(parts[1].Trim());
                decimal amount = decimal.Parse(parts[2].Trim());
                LoanStatus status = (LoanStatus)Enum.Parse(typeof(LoanStatus), parts[3].Trim());

                return new LoanRequest(loanId, clientId, amount, status);
            }
            catch (Exception ex)
            {
                Console.WriteLine("სესხის ხაზის დამუშავების შეცდომა: " + ex.Message);
                return null;
            }
        }
    }
}
