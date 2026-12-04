using UnityEngine;
using UnityEngine.UIElements;

public class ButtonClick : MonoBehaviour
{
    private PanelRenderer _panelRenderer;
    private Button SignInButton;
    private int _uiVersion;

    private void OnEnable()
    {
        _panelRenderer = GetComponent<PanelRenderer>();

        // Register the callback that fires once the UXML tree is ready (or reloaded)
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable()
    {
        if (_panelRenderer != null)
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        // Prevent duplicate event registrations if the UI hasn't structurally changed
        if (_uiVersion == version) return;
        _uiVersion = version;

        // Find the button using the exact Name set in UI Builder
        SignInButton = root.Q<Button>("SignInButton");

        if (SignInButton != null)
        {
            SignInButton.clicked += OnSignInButtonClicked;
        }
    }

    private void OnSignInButtonClicked()
    {
        Debug.Log("SignInButton was clicked!");
    }
}