using UnityEngine.UIElements;

// Manager > Menu Items (mockup slides 94-111).
/*
public class ManageMenuScreen : UIScreen
{
    TableRows table;

    protected override void OnBind(VisualElement root)
    {
        table = new TableRows(root, root.Q<ScrollView>("MenuRows"), root.Q("RowActionMenu"),
            "menu-col-actions", "menu-col-id", "menu-col-name", "menu-col-type", "menu-col-sizes", "menu-col-cost");

        root.OnClick("NewItemButton", () =>
            UIManager.Instance.Modal<MenuItemModal>().OpenAdd(item =>
                table.AddRow(new[] { table.NextId().ToString(), item.Name, item.Type, item.Sizes, item.Cost })));

        root.OnClick("EditItemButton", EditSelected);
        root.OnClick("DeleteItemButton", () =>
        {
            // TODO: delete the item in the backend.
            table.RemoveRow(table.SelectedRow);
        });
    }

    protected override void Refresh()
    {
        table.HideMenu();
        // TODO: rebuild the rows in "MenuRows" from the backend.
    }

    void EditSelected()
    {
        table.HideMenu();
        var row = table.SelectedRow;
        var values = table.Read(row); // id, name, type, sizes, cost

        UIManager.Instance.Modal<MenuItemModal>().OpenEdit(
            new MenuItemModal.Item { Name = values[1], Type = values[2], Sizes = values[3], Cost = values[4] },
            item => table.Write(row, new[] { values[0], item.Name, item.Type, item.Sizes, item.Cost }));
    }
}

*/
public class ManageMenuScreen : UIScreen
{
    TableRows table;

    protected override void OnBind(VisualElement root)
    {
        table = new TableRows(root, root.Q<ScrollView>("MenuRows"), root.Q("RowActionMenu"),
            "menu-col-actions", "menu-col-id", "menu-col-name", "menu-col-type", "menu-col-sizes", "menu-col-cost");

        root.OnClick("NewItemButton", () =>
            UIManager.Instance.Modal<MenuItemModal>().OpenAdd(item =>
            {
                StartCoroutine(MenuAPI.Post(item,
                    (response) =>
                    {
                        table.AddRow(new[]
                        {
                            response.Id.ToString(),
                            response.Name,
                            response.Type,
                            response.Sizes,
                            response.Cost
                        });

                        UIManager.Instance.ShowSuccess("Item successfully added");
                    },
                    (error) =>
                    {
                        ShowCardError(error);
                        UIManager.Instance.ShowError("Failed to add menu item.");
                    }
                ));
            }));

        root.OnClick("EditItemButton", EditSelected);
        root.OnClick("DeleteItemButton", () =>
        {
            var row = table.SelectedRow;
            if (row == null) return;

            var values = table.Read(row);
            int id = int.Parse(values[0]);

            StartCoroutine(MenuAPI.Delete(id,
                (response) =>
                {
                    table.RemoveRow(row);
                    UIManager.Instance.ShowSuccess("Item successfully deleted");
                },
                (error) =>
                {
                    ShowCardError(error);
                    UIManager.Instance.ShowError("Failed to delete menu item.");
                }
            ));
        });
    }

    protected override void Refresh()
    {
        table.HideMenu();

        // TODO: rebuild the rows in "MenuRows" from the backend.
        StartCoroutine(MenuAPI.GetAll(
            (response) =>
            {
                table.ClearRows();

                foreach (var item in response.Items)
                {
                    table.AddRow(new[]
                    {
                        item.Id.ToString(),
                        item.Name,
                        item.Type,
                        item.Sizes,
                        item.Cost
                    });
                }
            },
            (error) =>
            {
                ShowCardError(error);
                UIManager.Instance.ShowError("Failed to load menu items.");
            }
        ));
    }

    void EditSelected()
    {
        table.HideMenu();
        var row = table.SelectedRow;
        var values = table.Read(row); // id, name, type, sizes, cost
        int id = int.Parse(values[0]);

        UIManager.Instance.Modal<MenuItemModal>().OpenEdit(
            new MenuItemModal.Item { Name = values[1], Type = values[2], Sizes = values[3], Cost = values[4] },
            item =>
            {
                StartCoroutine(MenuAPI.Put(id, item,
                    (response) =>
                    {
                        table.Write(row, new[]
                        {
                            values[0],
                            response.Name,
                            response.Type,
                            response.Sizes,
                            response.Cost
                        });

                        UIManager.Instance.ShowSuccess("Item successfully modified");
                    },
                    (error) =>
                    {
                        ShowCardError(error);
                        UIManager.Instance.ShowError("Failed to update menu item.");
                    }
                ));
            });
    }
}