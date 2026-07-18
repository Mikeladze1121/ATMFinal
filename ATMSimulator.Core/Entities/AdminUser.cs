namespace ATMSimulator.Core.Entities
{
    public class AdminUser : User
    {
        public AdminUser(int id, string username, string passwordHash)
            : base(id, username, passwordHash)
        {
        }

        public override UserRole Role
        {
            get { return UserRole.Admin; }
        }
    }
}
