using System;
using System.Globalization;
using System.Linq;
using UnityEngine.UIElements;

// Order dashboard (mockup slides 30, 77).
public class OrderDashboardScreen : UIScreen
{
    // The backend estimates every order at 25 minutes (order_routes.py).
    const int EstimatedMinutes = 25;

    ScrollView rows;

    protected override void OnBind(VisualElement root)
    {
        rows = root.Q<ScrollView>("OrderRows");
        root.OnClick("PlaceOrderButton", () => UIManager.Instance.OpenModal(ModalID.PLACE_ORDER));
    }

    protected override void Refresh()
    {
        // Rebuild the rows in "OrderRows" from today's orders (this also removes the uxml's sample rows).
        rows.Clear();
        StartCoroutine(OrderAPI.GetAllToday(
            today =>
            {
                rows.Clear();
                foreach (var order in today.Orders ?? new OrderRecord[0]) AddRow(order);
            },
            error => UIManager.Instance.ShowError("Could not load today's orders.")));
    }

    void AddRow(OrderRecord order)
    {
        var row = new VisualElement();
        row.AddToClassList("table__row");

        AddCell(row, "order-col-id").Add(Text(order.ID.ToString(), "table__text"));
        var name = Text(order.Phone ?? "", "table__text");   // replaced by the customer's name below
        AddCell(row, "order-col-name").Add(name);
        AddCell(row, "order-col-time").Add(Text(FormatTime(order.OrderDate), "table__text"));
        var contents = AddCell(row, "order-col-contents");
        AddCell(row, "order-col-wait").Add(Text(WaitTime(order.OrderDate), "table__text"));
        // The backend has no order status yet, so this shows pickup / delivery.
        AddCell(row, "order-col-status").Add(Text(order.FulfillmentType ?? "", "table__text"));
        rows.Add(row);

        // Today's list doesn't include customer names or items, so fetch them per order.
        if (!string.IsNullOrEmpty(order.Phone))
            StartCoroutine(CustomerAPI.Get(order.Phone, customer => name.text = customer.Name, error => { }));

        StartCoroutine(OrderAPI.Get(order.ID, full =>
        {
            foreach (var item in full.Items ?? new OrderItemRecord[0])
            {
                contents.Add(Text($"{item.Description} x{item.Quantity}", "table__text"));
                if (!string.IsNullOrEmpty(item.Sauce)) contents.Add(Text("•    " + item.Sauce, "table__bullet"));
                foreach (var topping in (item.Toppings ?? "").Split(',').Select(t => t.Trim()).Where(t => t != ""))
                    contents.Add(Text("•    " + topping, "table__bullet"));
            }
        }, error => { }));
    }

    // "2026-12-05 13:06:55" -> "1:06PM\n12/5/2026", like the mockup.
    static string FormatTime(string orderDate) =>
        TryParse(orderDate, out var time) ? time.ToString("h:mmtt\nM/d/yyyy", CultureInfo.InvariantCulture) : orderDate ?? "";

    static string WaitTime(string orderDate)
    {
        if (!TryParse(orderDate, out var time)) return "";
        var left = EstimatedMinutes - (int)(DateTime.Now - time).TotalMinutes;
        return Math.Max(0, left) + " min";
    }

    static bool TryParse(string orderDate, out DateTime time) =>
        DateTime.TryParseExact(orderDate, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    static VisualElement AddCell(VisualElement row, string column)
    {
        var cell = new VisualElement();
        cell.AddToClassList("table__cell");
        cell.AddToClassList(column);
        row.Add(cell);
        return cell;
    }

    static Label Text(string text, string className)
    {
        var label = new Label(text);
        label.AddToClassList(className);
        return label;
    }
}
