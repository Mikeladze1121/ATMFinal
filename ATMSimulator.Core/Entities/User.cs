namespace ATMSimulator.Core.Entities
{
    //საერთო კლასი ყველა მომხმარებლისთვის
    //პაროლი აქ ინახება უკვე დაჰეშილი სახით,არასდროს ღია ტექსტად
    public abstract class User
    {
        public int Id { get; }
        public string Username { get; }
        public string PasswordHash { get; }

        protected User(int id, string username, string passwordHash)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
        } 

        //თითოეული ქვეკლასი თავად ეუბნება სისტემას თავის როლს
        public abstract UserRole Role { get; }
    }
}
