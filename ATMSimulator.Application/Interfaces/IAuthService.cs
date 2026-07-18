using ATMSimulator.Core.Entities;

namespace ATMSimulator.Application.Interfaces
{
    public interface IAuthService
    {
        bool Register(string username, string password, out string error);
        User Login(string username, string password, out string error);
    }
}
