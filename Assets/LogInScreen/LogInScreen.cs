using UnityEngine.UIElements;

// "Sign in to Access Dashboard" (mockup slides 1, 15-21, 27-29).
public class LogInScreen : UIScreen
{
    protected override void OnBind(VisualElement root)
    {
        root.OnClick("SignInButton", SignIn);
        root.OnClick("CreateAccountLink", () => UIManager.Instance.Show(ScreenID.REGISTER_CODE));
        root.OnClick("ForgotPasswordLink", () => UIManager.Instance.Show(ScreenID.FORGOT_PASSWORD));
    }

    protected override void Refresh()
    {
        HideCardError();
        Root.ClearFields("UsernameField", "PasswordField");
    }

    void SignIn()
    {
        var username = Root.FieldText("UsernameField");
        var password = Root.FieldText("PasswordField");

        if (username == "" || password == "")
        {
            ShowCardError("Password or username missing");
            return;
        }
        
        LoginInfo data = new LoginInfo();
        data.Username = username;
        data.Password = password;
        bool isManager = username.ToLower().StartsWith("manager");

        StartCoroutine(AccountAPI.Login(data,
            (response) =>
            {
                Session.LogIn(username, response.ID);
                HideCardError();

                UIManager.Instance.Modal<SuccessPopup>().Open(
                    "LOGIN SUCCESSFUL",
                    "You have successfully signed into your account.",
                    "Go to Dashboard",
                    () => UIManager.Instance.Show(ScreenID.ORDER_DASHBOARD));
            },
            (error) =>
            {
                // the backend answers 401 for a wrong username or password
                ShowCardError(error != null && error.Contains("401")
                    ? "You have entered an incorrect username or password."
                    : "Could not reach the server. Please try again.");
            }
        ));
    }
}
