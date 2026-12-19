public static class OrderView
{
    private static readonly string[] _preOrderOptions = ["View menu", "View current orders", "Finish order and proceed", "Cancel orders"];

    public static List<OrderLineModel>? AskForOrder()
    {
        List<MenuItemModel> menuItems = MenuLogic.GetNonAdminMenuItems();
        List<OrderLineModel> orderLines = [];

        if (menuItems.Count == 0)
        {
            return orderLines;
        }

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== PRE-ORDER DISHES ===");
            switch (Menu.InteractiveMenu(_preOrderOptions))
            {
                case 0:
                    orderLines = MakeOrder(menuItems, orderLines);
                    break;
                case 1:
                    ShowOrder(orderLines);
                    break;
                case 2:
                    return orderLines;
                case 3:
                    return null;
            }
        }
    }

    private static List<OrderLineModel> MakeOrder(List<MenuItemModel> menuItems, List<OrderLineModel> orderLines)
    {
        Console.WriteLine();
        MenuView.PrintItems(menuItems);

        while (true)
        {
            Console.Write("Enter dish number (or 0 to stop adding): ");
            if (!int.TryParse(Console.ReadLine(), out int itemNumber))
            {
                Console.WriteLine("Please enter a valid number.");
                Thread.Sleep(1000);
                continue;
            }

            if (itemNumber == 0)
            {
                return orderLines;
            }

            MenuItemModel? selectedItem = menuItems.FirstOrDefault(item => item.Id == itemNumber);
            if (selectedItem == null)
            {
                Console.WriteLine("Please enter a dish number shown in the menu.");
                continue;
            }

            if (!OrderLogic.CanOrder(UserLogic.CurrentAccount, selectedItem))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You must be at least 18 years old to order this item.");
                Console.ResetColor();
                continue;
            }

            Console.Write($"How many of '{selectedItem.Name}' would you like? ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 1)
            {
                Console.WriteLine("Quantity must be at least 1.");
                continue;
            }

            OrderLogic.AddOrUpdateLine(orderLines, selectedItem, quantity);

            Console.WriteLine($"Added {quantity}x {selectedItem.Name} to your order.");

            Console.Write("Add another item? (yes/no): ");
            string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (answer == "n" || answer == "no")
            {
                return orderLines;
            }
        }
    }

    private static void ShowOrder(List<OrderLineModel> orderLines)
    {
        Console.Clear();
        Console.WriteLine("=== YOUR CURRENT ORDER ===");

        if (orderLines.Count == 0)
        {
            Console.WriteLine("Your order is currently empty.");
            Thread.Sleep(2000);
            return;
        }

        foreach (OrderLineModel line in orderLines)
        {
            double lineTotal = line.MenuItem.UnitPrice * line.Quantity;
            Console.WriteLine($"{line.Quantity}x {line.MenuItem.Name,-35} EUR {lineTotal,7:F2}");
        }

        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Total: EUR {OrderLogic.GetTotal(orderLines):F2}");

        Console.WriteLine("Press enter to go back");
        Console.ReadLine();
    }
}
