namespace ATMSimulator.Application.Validation
{
    //ვალიდაციები
    public static class InputValidator
    {
        public static bool IsValidUsername(string username, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(username))
            {
                error = "მომხმარებლის სახელი არ შეიძლება იყოს ცარიელი";
                return false;
            }

            return true;
        }

        public static bool IsValidPassword(string password, out string error)
        {
            error = "";

            if (string.IsNullOrEmpty(password) || password.Length < 4)
            {
                error = "პაროლი უნდა იყოს მინიმუმ 4 სიმბოლო";
                return false;
            }

            return true;
        }

        public static bool IsValidAmount(string input, out decimal amount)
        {
            amount = 0;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            if (!decimal.TryParse(input, out amount))
                return false;

            if (amount <= 0)
                return false;

            return true;
        }
    }
}
