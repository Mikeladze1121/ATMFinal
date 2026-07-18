using System.Collections.Generic;

namespace ATMSimulator.Core.Entities
{
    public class ClientUser : User
    {
        public Account Account { get; }
        public List<LoanRequest> Loans { get; }

        public ClientUser(int id, string username, string passwordHash, Account account, List<LoanRequest> loans)
            : base(id, username, passwordHash)
        {
            Account = account;
            Loans = loans ?? new List<LoanRequest>();
        }

        public override UserRole Role
        {
            get { return UserRole.Client; }
        }
    }
}
