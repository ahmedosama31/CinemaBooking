namespace CinemaBooking
{
    public static class CurrentUser
    {
        public static int AccountID;
        public static string Username;
        public static string FullName;
        public static string Role; // CUSTOMER, CLERK, or ADMIN

        public static void Logout()
        {
            AccountID = 0;
            Username = null;
            FullName = null;
            Role = null;
        }
    }
}
