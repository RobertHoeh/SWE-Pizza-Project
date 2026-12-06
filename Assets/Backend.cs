using System;
using System.Collections;
using System.Text;
using Newtonsoft.Json;
using Unity.VisualScripting;
using Unity.VisualScripting.AssemblyQualifiedNameParser;
using UnityEngine;
using UnityEngine.Networking;

public class Backend : MonoBehaviour
{
    [SerializeField] string backendURL = "http://localhost:8000";

    static string BackendURL;

    private void Awake()
    {
        BackendURL = backendURL;

        EmployeeAPI.sectionURL = $"{backendURL}/employee";
        CustomerAPI.sectionURL = $"{backendURL}/customer";
        OrderAPI.sectionURL = $"{backendURL}/order";
        AccountAPI.sectionURL = backendURL;
        MenuAPI.sectionURL = $"{backendURL}/menu";
    }

    // On startup, check the backend can be reached by asking for the menu.
    private void Start()
    {
        StartCoroutine(MenuAPI.GetAll(
            menu =>
            {
                Debug.Log($"Connected to the backend at {backendURL}");
                if (UIManager.Instance != null) UIManager.Instance.ShowSuccess("Connected to the server");
            },
            error =>
            {
                Debug.LogWarning($"Could not connect to the backend at {backendURL}: {error}");
                if (UIManager.Instance != null) UIManager.Instance.ShowError("Could not connect to the server");
            }));
    }

    // Fields left null aren't sent, so partial updates only change what was filled in.
    static readonly JsonSerializerSettings jsonSettings = new JsonSerializerSettings
    {
        NullValueHandling = NullValueHandling.Ignore
    };

    static string ToJson<T>(T data) => JsonConvert.SerializeObject(data, jsonSettings);

    // Action<string> callbacks get the raw reply text (e.g. {"message": "..."}).
    static T FromJson<T>(string json) =>
        typeof(T) == typeof(string) ? (T)(object)json : JsonConvert.DeserializeObject<T>(json, jsonSettings);

    public static IEnumerator Get<TRes>(string url, Action<TRes> onDone, Action<string> onError = null)
    {
        using var req = UnityWebRequest.Get(url);
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}");
            onError?.Invoke(req.error);
            yield break;
        }

        var parsed = FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Post<TReq, TRes>(string url, TReq data, Action<TRes> onDone, Action<string> onError = null)
    {
        string json = ToJson(data);

        using var req = UnityWebRequest.Post(url, json, "application/json");
        req.timeout = 10;

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}\n{req.downloadHandler.text}");
            onError?.Invoke(req.error);
            yield break;
        }

        var parsed = FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Put<TReq, TRes>(string url, TReq data, Action<TRes> onDone, Action<string> onError = null)
    {
        string json = ToJson(data);

        byte[] bytes = Encoding.UTF8.GetBytes(json);

        using var req = UnityWebRequest.Put(url, json);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}\n{req.downloadHandler.text}");
            onError?.Invoke(req.error);
            yield break;
        }

        var parsed = FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Delete<TRes>(string url, Action<TRes> onDone, Action<string> onError = null)
    {
        using var req = UnityWebRequest.Delete(url);

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}");
            onError?.Invoke(req.error);
            yield break;
        }

        var parsed = FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }
}

public static class EmployeeAPI
{
    public static string sectionURL;

    public static IEnumerator Get(int EmployeeID, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{EmployeeID}", onDone, onError);

    public static IEnumerator Post(EmployeeRecord data, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/", data, onDone, onError);

    public static IEnumerator Put(int EmployeeID, EmployeeRecord data, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{EmployeeID}", data, onDone, onError);

    public static IEnumerator Delete(int EmployeeID, Action<string> onDone, Action<string> onError = null) =>
        Backend.Delete($"{sectionURL}/{EmployeeID}", onDone, onError);

    public static IEnumerator GetAll(Action<AllEmployees> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/all", onDone, onError);
}

public static class CustomerAPI
{
    public static string sectionURL;

    // The backend looks the customer up by phone number first, then by name.
    public static IEnumerator Get(string phoneOrName, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{Uri.EscapeDataString(phoneOrName)}", onDone, onError);

    public static IEnumerator Post(CustomerRecord data, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/", data, onDone, onError);

    // Only the fields filled in on data are changed.
    public static IEnumerator Put(string phone, CustomerRecord data, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{Uri.EscapeDataString(phone)}", data, onDone, onError);

    public static IEnumerator Delete(string phone, Action<string> onDone, Action<string> onError = null) =>
        Backend.Delete($"{sectionURL}/{Uri.EscapeDataString(phone)}", onDone, onError);
}

public static class OrderAPI
{
    public static string sectionURL;

    public static IEnumerator Get(int OrderID, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{OrderID}", onDone, onError);

    public static IEnumerator GetAllToday(Action<AllOrders> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/alltoday", onDone, onError);

    public static IEnumerator Post(OrderInfo data, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}", data, onDone, onError);

    // Only the fields filled in on data are changed.
    public static IEnumerator Put(int OrderID, OrderInfo data, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{OrderID}", data, onDone, onError);
}

public static class AccountAPI
{
    public static string sectionURL;

    // Replies with the signed-in employee (password left blank).
    public static IEnumerator Login(LoginInfo data, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/login", data, onDone, onError);

    // Replies with the new employee. The backend answers 400 for a wrong sign-up code.
    public static IEnumerator Signup(SignupInfo data, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/signup", data, onDone, onError);

    // The backend answers 400 for a wrong sign-up code.
    public static IEnumerator ValidateCode(ValidateInfo data, Action<string> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/validatecode", data, onDone, onError);

    // TODO: the routes below aren't on the backend yet.

    public static IEnumerator ResetPassword(LoginInfo data, Action<string> onDone, Action<string> onError = null) =>
    Backend.Post($"{sectionURL}/reset-password", data, onDone, onError);

    public static IEnumerator ForgotPassword(ForgotPasswordInfo data, Action<string> onDone, Action<string> onError = null) =>
    Backend.Post($"{sectionURL}/forgot-password", data, onDone, onError);
}

public static class MenuAPI
{
    public static string sectionURL;

    public static IEnumerator GetAll(Action<AllMenuItems> onDone,Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/all", onDone, onError);

    public static IEnumerator Get(int MenuID, Action<MenuItemRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{MenuID}", onDone, onError);

    // TODO: the routes below aren't on the backend yet.
    public static IEnumerator Post(MenuItemModal.Item data,Action<MenuItemRecord> onDone,Action<string> onError = null) =>
        Backend.Post($"{sectionURL}", data, onDone, onError);

    public static IEnumerator Put(int MenuID, MenuItemModal.Item data,Action<MenuItemRecord> onDone,Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{MenuID}", data, onDone, onError);

    public static IEnumerator Delete(int MenuID,Action<string> onDone,Action<string> onError = null) =>
        Backend.Delete($"{sectionURL}/{MenuID}", onDone, onError);
}
