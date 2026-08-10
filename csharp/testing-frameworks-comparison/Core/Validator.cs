namespace Core
{
    public static class Validator
    {
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            int atIdx = email.IndexOf('@');
            int dotIdx = email.LastIndexOf('.');

            return atIdx > 0 && dotIdx > atIdx + 1 && dotIdx < email.Length - 1;
        }

        public static void EnsureAdult(int age)
        {
            if (age < 18)
                throw new ArgumentException("User must be 18+");
        }

        public static bool IsValidLogin(string login)
        {
            if (string.IsNullOrWhiteSpace(login) || login.Length < 5)
                return false;

            return login.All(c => char.IsLetterOrDigit(c) || c == '_');
        }
    }
}
