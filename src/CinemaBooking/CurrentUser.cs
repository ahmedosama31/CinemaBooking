namespace CinemaBooking
{
    // The signed-in user. Set it after a successful login, clear it on logout.
    // Every form can read it, e.g. CurrentUser.AccountID or CurrentUser.Role == "ADMIN".
    public static class CurrentUser
    {
        public static int AccountID;
        public static string Username;
        public static string FullName;
        public static string Role;      // CUSTOMER, CLERK or ADMIN

        public static void Logout()
        {
            AccountID = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}
