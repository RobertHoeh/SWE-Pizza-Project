// Who is signed in. Screens read this to fill in the navbar.
// TODO: fill this from the backend's sign-in response (see LogInScreen.SignIn).
public static class Session
{
    public static string Username { get; private set; }
    public static bool LoggedIn => !string.IsNullOrEmpty(Username);

    public static void LogIn(string username) => Username = username;

    public static void LogOut() => Username = null;
}
