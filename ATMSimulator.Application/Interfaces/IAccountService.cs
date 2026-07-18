using ATMSimulator.Core.Entities;

namespace ATMSimulator.Application.Interfaces
{
    public interface IAccountService
    {
        decimal GetBalance(ClientUser client);
        bool Deposit(ClientUser client, decimal amount, out string error);
        bool Withdraw(ClientUser client, decimal amount, out string error);
    }
}
