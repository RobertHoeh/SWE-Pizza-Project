using UnityEngine.UIElements;

// "Create an Account" code entry (mockup slides 2-5).
public class RegisterCodeScreen : UIScreen
{
    protected override void OnBind(VisualElement root)
    {
        root.OnClick("GoToRegistrationButton", Submit);
    }

    protected override void Refresh()
    {
        HideCardError();
        Root.ClearFields("CodeField");
    }

    void Submit()
    {
        var code = Root.FieldText("CodeField");
        if (code == "")
        {
            ShowCardError("Code field is not filled in. Ensure the field is filled in before submitting.");
            return;
        }

        StartCoroutine(AccountAPI.ValidateCode(new ValidateInfo { SingupCode = code },
            response =>
            {
                Code = code;
                UIManager.Instance.Show(ScreenID.REGISTER);
            },
            error => ShowCardError(error != null && error.Contains("400")
                ? "You have entered an incorrect code. Try again or contact manager for help"
                : "Could not reach the server. Please try again.")));
    }

    // The code that was accepted, sent again with the registration form.
    public static string Code { get; private set; }
}
