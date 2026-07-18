namespace ATMSimulator.Core.Interfaces
{
    //ჰეშირების ბიბლიოთეკა
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string passwordHash);
    }
}
