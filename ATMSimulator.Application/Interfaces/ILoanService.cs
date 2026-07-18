using System.Collections.Generic;
using ATMSimulator.Core.Entities;

namespace ATMSimulator.Application.Interfaces
{
    public interface ILoanService
    {
        bool RequestLoan(ClientUser client, decimal amount, out string error);
        List<LoanRequest> GetPendingLoans();
        bool ApproveLoan(int loanId, out string error);
        bool RejectLoan(int loanId, out string error);
    }
}
