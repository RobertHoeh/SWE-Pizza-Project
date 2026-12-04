using System;
using System.Collections;
using System.Text;
using Unity.VisualScripting;
using Unity.VisualScripting.AssemblyQualifiedNameParser;
using UnityEngine;
using UnityEngine.Networking;

// Fix for records (from the internet)
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

public class Backend : MonoBehaviour
{
    [SerializeField] string backendURL;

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

        var parsed = JsonUtility.FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Post<TReq, TRes>(string url, TReq data, Action<TRes> onDone, Action<string> onError = null)
    {
        string json = JsonUtility.ToJson(data);

        using var req = UnityWebRequest.Post(url, json, "application/json");
        req.timeout = 10;

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}\n{req.downloadHandler.text}");
            onError?.Invoke(null);
            yield break;
        }

        var parsed = JsonUtility.FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Put<TReq, TRes>(string url, TReq data, Action<TRes> onDone, Action<string> onError = null)
    {
        string json = JsonUtility.ToJson(data);

        byte[] bytes = Encoding.UTF8.GetBytes(json);

        using var req = UnityWebRequest.Put(url, json);
        req.SetRequestHeader("Content-Type", "application/json");

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}\n{req.downloadHandler.text}");
            onError?.Invoke(null);
            yield break;
        }

        var parsed = JsonUtility.FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }

    public static IEnumerator Delete<TRes>(string url, Action<TRes> onDone, Action<string> onError = null)
    {
        using var req = UnityWebRequest.Delete(url);

        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"{req.responseCode} {req.error}");
            onError?.Invoke(null);
            yield break;
        }

        var parsed = JsonUtility.FromJson<TRes>(req.downloadHandler.text);

        onDone.Invoke(parsed);
    }
}

public static class EmployeeAPI
{
    public static string sectionURL;

    public static IEnumerator Get(int EmployeeID, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{EmployeeID}", onDone, onError);

    public static IEnumerator Post(EmployeeRecord data, Action<EmployeeRecord> onDone, Action<string> onError = null) =>
        Backend.Post(sectionURL, data, onDone, onError);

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

    public static IEnumerator GetName(string name, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{name}", onDone, onError);

    public static IEnumerator GetID(int CustomerID, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{CustomerID}", onDone, onError);

    public static IEnumerator Post(CustomerRecord data, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}", data, onDone, onError);

    public static IEnumerator Put(int CustomerID, CustomerRecord data, Action<CustomerRecord> onDone, Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{CustomerID}", data, onDone, onError);
}

public static class OrderAPI
{
    public static string sectionURL;

    public static IEnumerator Get(int OrderID, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/{OrderID}", onDone, onError);

    public static IEnumerator GetAllToday(Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Get($"{sectionURL}/alltoday", onDone, onError);

    public static IEnumerator Post(OrderRecord data, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}", data, onDone, onError);

    public static IEnumerator Put(int OrderID, OrderRecord data, Action<OrderRecord> onDone, Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{OrderID}", data, onDone, onError);
}

public static class AccountAPI
{
    public static string sectionURL;

    public static IEnumerator Login(LoginInfo data, Action<string> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/login", data, onDone, onError);

    public static IEnumerator Signup(SignupInfo data, Action<string> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/signup", data, onDone, onError);

    public static IEnumerator ValidateCode(ValidateInfo data, Action<string> onDone, Action<string> onError = null) =>
        Backend.Post($"{sectionURL}/signup", data, onDone, onError);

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

    public static IEnumerator Post(MenuItemModal.Item data,Action<MenuItemRecord> onDone,Action<string> onError = null) =>
        Backend.Post($"{sectionURL}", data, onDone, onError);

    public static IEnumerator Put(int MenuID, MenuItemModal.Item data,Action<MenuItemRecord> onDone,Action<string> onError = null) =>
        Backend.Put($"{sectionURL}/{MenuID}", data, onDone, onError);

    public static IEnumerator Delete(int MenuID,Action<string> onDone,Action<string> onError = null) =>
        Backend.Delete($"{sectionURL}/{MenuID}", onDone, onError);
}
