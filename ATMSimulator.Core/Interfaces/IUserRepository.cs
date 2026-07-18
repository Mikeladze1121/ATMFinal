using System.Collections.Generic;
using ATMSimulator.Core.Entities;

namespace ATMSimulator.Core.Interfaces
{
    
    public interface IUserRepository
    {
        List<User> LoadUsers();
        void SaveUsers(List<User> users);
        int GetNextUserId(List<User> users);
        int GetNextLoanId(List<User> users);
    }
}
