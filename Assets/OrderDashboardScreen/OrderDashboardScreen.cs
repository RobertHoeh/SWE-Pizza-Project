using UnityEngine.UIElements;

// Order dashboard (mockup slides 30, 77).
public class OrderDashboardScreen : UIScreen
{
    protected override void OnBind(VisualElement root)
    {
        root.OnClick("PlaceOrderButton", () => UIManager.Instance.OpenModal(ModalID.PLACE_ORDER));
    }

    protected override void Refresh()
    {
        // TODO: rebuild the rows in "OrderRows" from the backend's current orders.
    }
}
