using System;
using Newtonsoft.Json;

// [JsonProperty("...")] gives the name the backend uses for a field, so the C#
// names can stay as they are. Fields left null are not sent at all, which is
// what lets the same class be used for the backend's "Partial" update routes.

[Serializable]
public class EmployeeRecord
{
    [JsonProperty("UserID")] public int? ID;
    public string Role;
    public string Email;
    public string Password;
    public string Name;
    [JsonProperty("Contact_No")] public string Contact;
}

[Serializable]
public class CustomerRecord
{
    [JsonProperty("Phone_Number")] public string Phone;
    public string Name;
    [JsonProperty("Charge_Account")] public string ChargeAccount;
    [JsonProperty("Address_ID")] public int? AddressID;
    [JsonProperty("Street_Address")] public string StreetAddress;
    public string City;
    public string State;
    [JsonProperty("Zip_Codes")] public string[] ZipCodes;
    [JsonProperty("Closest_Intersection")] public string ClosestIntersection;
    [JsonProperty("Subdivision_Name")] public string Subdivision;
}

// An order as the backend sends it back (GET /order/..., and the reply to
// creating or updating one).
[Serializable]
public class OrderRecord
{
    [JsonProperty("OrderID")] public int ID;
    [JsonProperty("Order_Date")] public string OrderDate;
    [JsonProperty("Fulfillment_Type")] public string FulfillmentType;
    [JsonProperty("Delivery_Fee")] public float DeliveryFee;
    [JsonProperty("Total_Price")] public float TotalPrice;
    public int UserID;
    [JsonProperty("Payment_ID")] public string PaymentID;
    [JsonProperty("Phone_Number")] public string Phone;

    // Only in replies for a single order
    [JsonProperty("Payment_Method")] public string PaymentMethod;
    [JsonProperty("Card_Type")] public string CardType;
    [JsonProperty("Amount_Paid")] public float? AmountPaid;
    public bool? Paid;
    public OrderItemRecord[] Items;

    // Only in the reply to creating an order
    [JsonProperty("Estimated_Pickup_Time")] public string EstimatedPickupTime;
}

// One item of an order as the backend sends it back. Toppings come back as
// one comma-separated string.
[Serializable]
public class OrderItemRecord
{
    [JsonProperty("Order_Item_ID")] public int ID;
    [JsonProperty("Item_ID")] public int ItemID;
    public string Description;
    public string Size;
    public string Crust;
    public string Sauce;
    public string Toppings;
    public int Quantity;
    [JsonProperty("Item_Cost")] public float ItemCost;
}

// What gets sent to create an order (POST /order) or change one (PUT /order/{id}).
// For a change, only fill in the fields that should change.
[Serializable]
public class OrderInfo
{
    public int? UserID;
    [JsonProperty("Phone_Number")] public string Phone;
    [JsonProperty("Fulfillment_Type")] public string FulfillmentType;   // "Delivery" or "Pickup"
    [JsonProperty("Delivery_Fee")] public float? DeliveryFee;
    public OrderItem[] Items;
    [JsonProperty("Payment_Method")] public string PaymentMethod;       // "Cash", "Card" or "Charge_Account"
    [JsonProperty("Card_Type")] public string CardType;
    [JsonProperty("Required_Signature")] public bool? RequiredSignature;
    [JsonProperty("Total_Price")] public float? TotalPrice;
}

// One item being sent as part of an order.
[Serializable]
public class OrderItem
{
    [JsonProperty("Item_ID")] public int ItemID;
    public string Sauce;                                                // "Marinara", "Alfredo" or null
    public string[] Toppings;
    public int Quantity = 1;
    [JsonProperty("Item_Cost")] public float ItemCost;
}

// Used exclusively for the GetAll route for employees
[Serializable]
public class AllEmployees
{
    [JsonProperty("employees")] public EmployeeRecord[] Employees;
}

// Used exclusively for the GetAllToday route for orders
[Serializable]
public class AllOrders
{
    [JsonProperty("orders")] public OrderRecord[] Orders;
}

[Serializable]
public class LoginInfo
{
    [JsonProperty("username")] public string Username;
    [JsonProperty("password")] public string Password;
}

public class SignupInfo
{
    [JsonProperty("code")] public string SignupCode;
    [JsonProperty("employee")] public EmployeeRecord Employee;
}

public class ValidateInfo
{
    [JsonProperty("code")] public string SingupCode;
}

[System.Serializable]
public class ForgotPasswordInfo
{
    public string email;
}

[System.Serializable]
public class AllMenuItems
{
    [JsonProperty("items")] public MenuItemRecord[] Items;
    [JsonProperty("toppings")] public MenuToppingRecord[] Toppings;
}

// A row of the backend's menu table. The backend has no Name or Type column:
// Name is filled from Description and Type is left empty for now.
[System.Serializable]
public class MenuItemRecord
{
    [JsonProperty("Item_ID")] public int Id;
    [JsonProperty("Description")] public string Name;
    public string Type;
    [JsonProperty("Size")] public string Sizes;
    [JsonProperty("Price")] public string Cost;
    public string Crust;
    [JsonProperty("Sale_Deals")] public float? SaleDeals;
    [JsonProperty("Extra_Cost")] public float? ExtraCost;
    public string Image;
}

[System.Serializable]
public class MenuToppingRecord
{
    [JsonProperty("ToppingID")] public int Id;
    [JsonProperty("Topping_Name")] public string Name;
    public float Price;
}
