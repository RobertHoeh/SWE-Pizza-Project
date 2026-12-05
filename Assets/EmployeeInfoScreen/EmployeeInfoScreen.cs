using System.Linq;
using UnityEngine.UIElements;

// "EMPLOYEE INFORMATION" for the signed-in user (mockup slides 32-38).
// "Edit Information" unlocks the fields; pressing it again saves them.
// Department is never editable here.
public class EmployeeInfoScreen : UIScreen
{
    static readonly string[] Fields = { "NameField", "PhoneField", "EmailField", "UsernameField" };

    Button editButton;
    bool editing;
    string[] savedValues;

    protected override void OnBind(VisualElement root)
    {
        editButton = root.Q<Button>("EditInfoButton");
        root.OnClick("EditInfoButton", EditOrSave);
        root.OnClick("ResetPasswordButton", () => UIManager.Instance.Show(ScreenID.RESET_PASSWORD));
    }

    protected override void Refresh()
    {
        if (Session.LoggedIn) Root.SetField("UsernameField", Session.Username);
        SetEditing(false);

        if (Session.UserID == null) return;
        StartCoroutine(EmployeeAPI.Get(Session.UserID.Value,
            employee =>
            {
                Root.SetField("NameField", employee.Name ?? "");
                Root.SetField("PhoneField", employee.Contact ?? "");
                Root.SetField("EmailField", employee.Email ?? "");
            },
            error => UIManager.Instance.ShowError("Could not load your information.")));
    }

    // Saves name, phone and email (values in the same order as Fields) to the backend.
    // Username isn't stored on the backend, so it only changes on this page.
    void Save(string[] values, System.Action onSaved)
    {
        if (Session.UserID == null) { onSaved(); return; }

        var changes = new EmployeeRecord { Name = values[0], Contact = values[1], Email = values[2] };
        StartCoroutine(EmployeeAPI.Put(Session.UserID.Value, changes,
            employee => onSaved(),
            error => UIManager.Instance.ShowError("Could not save your information.")));
    }

    void EditOrSave()
    {
        if (!editing)
        {
            savedValues = Fields.Select(f => Root.FieldText(f)).ToArray();
            SetEditing(true);
            return;
        }

        if (Fields.Any(f => Root.FieldText(f) == ""))
        {
            UIManager.Instance.ShowError("One or more fields is not filled out");
            return;
        }

        var previous = savedValues;
        Save(Fields.Select(f => Root.FieldText(f)).ToArray(), () =>
        {
            SetEditing(false);
            UIManager.Instance.ShowSuccess("Information successfully changed.", undo: () =>
                Save(previous, () =>
                {
                    for (int i = 0; i < Fields.Length; i++) Root.SetField(Fields[i], previous[i]);
                }));
        });
    }

    void SetEditing(bool value)
    {
        editing = value;
        foreach (var f in Fields) Root.Q<TextField>(f).isReadOnly = !value;
        editButton.text = value ? "Save Information" : "Edit Information";
    }
}
