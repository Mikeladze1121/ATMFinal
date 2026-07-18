using System;
using System.Collections.Generic;
using System.Linq;
using ATMSimulator.Application.Interfaces;
using ATMSimulator.Core.Entities;
using ATMSimulator.Core.Interfaces;

namespace ATMSimulator.Application.Services
{
    //სესხის მოთხოვნა/დამტკიცება/უარყოფა
    public class LoanService : ILoanService
    {
        private readonly IUserRepository userRepository;
        private readonly List<User> users;

        public LoanService(IUserRepository userRepository, List<User> users)
        {
            this.userRepository = userRepository;
            this.users = users;
        }

        public bool RequestLoan(ClientUser client, decimal amount, out string error)
        {
            error = "";

            if (amount <= 0)
            {
                error = "სესხის თანხა უნდა იყოს დადებითი რიცხვი";
                return false;
            }

            bool hasPending = client.Loans.Any(l => l.Status == LoanStatus.Pending);
            if (hasPending)
            {
                error = "თქვენ უკვე გაქვთ განხილვის პროცესში მყოფი სესხის მოთხოვნა";
                return false;
            }

            int loanId = userRepository.GetNextLoanId(users);
            var loan = new LoanRequest(loanId, client.Id, amount);

            client.Loans.Add(loan);
            userRepository.SaveUsers(users);
            return true;
        }

        public List<LoanRequest> GetPendingLoans()
        {
            return users.OfType<ClientUser>()
                        .SelectMany(c => c.Loans)
                        .Where(l => l.Status == LoanStatus.Pending)
                        .ToList();
        }

        public bool ApproveLoan(int loanId, out string error)
        {
            error = "";
            var loan = FindLoan(loanId);

            if (loan == null)
            {
                error = "სესხის მოთხოვნა ვერ მოიძებნა";
                return false;
            }

            var client = users.OfType<ClientUser>().First(c => c.Id == loan.ClientId);

            loan.Approve();
            client.Account.Deposit(loan.Amount);
            userRepository.SaveUsers(users);
            return true;
        }

        public bool RejectLoan(int loanId, out string error)
        {
            error = "";
            var loan = FindLoan(loanId);

            if (loan == null)
            {
                error = "სესხის მოთხოვნა ვერ მოიძებნა";
                return false;
            }

            loan.Reject();
            userRepository.SaveUsers(users);
            return true;
        }

        private LoanRequest FindLoan(int loanId)
        {
            return users.OfType<ClientUser>()
                        .SelectMany(c => c.Loans)
                        .FirstOrDefault(l => l.Id == loanId);
        }
    }
}
