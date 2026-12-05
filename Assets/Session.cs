// Who is signed in. Screens read this to fill in the navbar.
public static class Session
{
    public static string Username { get; private set; }
    // The signed-in employee's id on the backend (from the sign-in reply).
    // Needed to load their information and to place orders.
    public static int? UserID { get; private set; }
    public static bool LoggedIn => !string.IsNullOrEmpty(Username);

    public static void LogIn(string username, int? userId = null)
    {
        Username = username;
        UserID = userId;
    }

    public static void LogOut()
    {
        Username = null;
        UserID = null;
    }
}
