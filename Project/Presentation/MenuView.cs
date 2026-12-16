public static class MenuView
{
    private static readonly string[] _editOptions = ["Hide/Show", "Update", "Delete", "Go back"];
    private static readonly string[] _propertyOptions = ["Name", "Description", "Menu type", "Category", "Price", "Adult item", "Save and go back"];

    public static void ShowMenu()
    {
        List<MenuItemModel> menuItems = MenuLogic.GetMenuItemsForDisplay();
        if (menuItems.Count == 0)
        {
            Console.WriteLine("There are currently no dishes available.");
            return;
        }

        // Created by Justin, potential AI
        // menuItems = ChooseMenu(menuItems);
        // if (menuItems.Count == 0) return;
        // string selectedMenu = menuItems[0].Menu;

        while (true)
        {
            // Created by Justin, potential AI
            // menuItems = MenuLogic.GetMenuItemsForDisplay()
            //     .Where(item => string.Equals(item.Menu, selectedMenu, StringComparison.OrdinalIgnoreCase))
            //     .ToList();
            Console.Clear();

            if (!Console.IsOutputRedirected) Console.Clear();
            PrintItems(menuItems, true);

            Console.WriteLine("Enter in id to select the item.");
            Console.WriteLine("Type 'back' to go back to admin panel.");

            string input = Console.ReadLine() ?? string.Empty;
            if (input.Equals("back", StringComparison.OrdinalIgnoreCase)) { return; }

            if (!int.TryParse(input, out int id))
            {
                Console.WriteLine("Invalid input, Enter a item id.");
                continue;
            }

            MenuItemModel? selectedItem = MenuLogic.FindById(id);
            if (selectedItem == null)
            {
                Console.WriteLine("No menu item was found with that id.");
                continue;
            }

            Edit(selectedItem);
        }
    }

    // Created by Justin, potential AI
    // public static List<MenuItemModel> ChooseMenu(List<MenuItemModel> menuItems)
    // {
    //     var menus = menuItems
    //         .GroupBy(item => item.Menu.Trim(), StringComparer.OrdinalIgnoreCase)
    //         .OrderBy(group => MenuOrder(group.Key))
    //         .ThenBy(group => group.Key, StringComparer.OrdinalIgnoreCase)
    //         .ToList();

    //     if (menus.Count == 0) return new List<MenuItemModel>();

    //     if (!Console.IsOutputRedirected) Console.Clear();
    //     Console.WriteLine("\n=== CHOOSE A MENU ===");
    //     string[] options = menus.Select(group => group.Key)
    //         .Append("Back")
    //         .ToArray();
    //     int choice = Menu.InteractiveMenu(options);

    //     if (choice == menus.Count) return new List<MenuItemModel>();
    //     return menus[choice].ToList();
    // }

    // Created by Justin, potential AI
    // private static int MenuOrder(string menu) => menu.Trim().ToLowerInvariant() switch
    // {
    //     "lunch" => 0,
    //     "diner" or "dinner" => 1,
    //     "dessert" or "desserts" or "desert" => 2,
    //     "drink" or "drinks" => 3,
    //     _ => 4
    // };

    public static void PrintItems(IReadOnlyList<MenuItemModel> menuItems, bool isAdmin = false)
    {
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("==========================================================================");
        Console.WriteLine("                            WHITE SMOKE MENU                              ");
        Console.WriteLine("==========================================================================");
        Console.ResetColor();

        string? category = null;
        foreach (MenuItemModel item in menuItems)
        {
            if (!string.Equals(category, item.Category, StringComparison.OrdinalIgnoreCase))
            {
                category = item.Category;
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\n[{category.ToUpperInvariant()}]");
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(new string('-', 74));
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"[{item.Id}] {item.Name,-45}");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" EUR {item.UnitPrice,6:F2}");
            if (MenuLogic.IsAdultItem(item))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  18+ item");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"  {item.Description}");
            if (isAdmin)
            {
                Console.WriteLine($"  {(item.IsViewable ? "Visible" : "Hidden")}");
            }
            Console.WriteLine();
            Console.ResetColor();
        }
    }

    public static void Edit(MenuItemModel menu)
    {
        while (true)
        {
            MenuItemModel? menuCopy = MenuLogic.FindById(menu.Id);

            Console.Clear();
            Console.WriteLine($"ID:          {menu.Id}");
            Console.WriteLine($"Name:        {menu.Name}");
            Console.WriteLine($"Description: {menu.Description}");
            Console.WriteLine($"Menu type:   {menu.Menu}");
            Console.WriteLine($"Category:    {menu.Category}");
            Console.WriteLine($"Price:       {menu.UnitPrice}");
            Console.WriteLine($"For adults:  {(menu.Adult ? "Yes" : "No")}");
            Console.WriteLine($"Viewable:    {(menu.IsViewable ? "Yes" : "No")} {(menuCopy?.IsViewable == menu.IsViewable ? "" : "(New)")}");
            Console.WriteLine();

            switch (Menu.InteractiveMenu(_editOptions))
            {
                case 0:
                    menu.IsViewable = menu.IsViewable ? false : true;
                    break;
                case 1:
                    EditProperties(menu);
                    break;
                case 2:
                    if (DeleteMenuItem(menu)) return;
                    break;
                case 3:
                    return;
            }
        }
    }

    private static bool DeleteMenuItem(MenuItemModel menu)
    {
        Console.Clear();
        List<ReservationModel> affected = MenuLogic.GetAffectedReservations(menu.Id);

        if (affected.Count > 0)
        {
            Console.WriteLine($"Affected reservations containing '{menu.Name}':");
            Console.WriteLine(new string('-', 60));
            foreach (ReservationModel res in affected)
            {
                Console.WriteLine($"Reservation #{res.Id} - {res.Date} ({res.TimeSlot}) - {res.PartySize}p - Table #{res.TableId}");
            }
            Console.WriteLine(new string('-', 60));
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine($"No reservations currently contain '{menu.Name}'.\n");
        }

        Console.WriteLine($"Are you sure you want to permanently delete '{menu.Name}'? This cannot be undone.\n");
        if (Menu.InteractiveMenu(["Yes, delete permanently", "No, cancel"]) != 0)
        {
            return false;
        }

        string? adminMessage = null;
        if (affected.Count > 0)
        {
            Console.Clear();
            Console.WriteLine("Do you want to leave a message for the affected customers?\n");
            if (Menu.InteractiveMenu(["Yes", "No"]) == 0)
            {
                Console.Write("Enter message for affected customers: ");
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    adminMessage = $"Notice from restaurant about ({menu.Description}): {input}";
                }
            }
        }

        MenuLogic.Delete(menu.Id, adminMessage);
        Console.WriteLine($"\n'{menu.Name}' has been permanently deleted. Press any key...");
        Console.ReadKey(true);
        return true;
    }

    private static void EditProperties(MenuItemModel menu)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Editing menu item {menu.Id}");
            Console.WriteLine();
            Console.WriteLine($"Name:        {menu.Name}");
            Console.WriteLine($"Description: {menu.Description}");
            Console.WriteLine($"Menu type:   {menu.Menu}");
            Console.WriteLine($"Category:    {menu.Category}");
            Console.WriteLine($"Price:       {menu.UnitPrice:F2}");
            Console.WriteLine($"Adult item:  {(menu.Adult ? "Yes" : "No")}");
            Console.WriteLine();

            int choice = Menu.InteractiveMenu(_propertyOptions);
            switch (choice)
            {
                case 0:
                    menu.Name = AskText("New name", menu.Name);
                    break;
                case 1:
                    menu.Description = AskText("New description", menu.Description);
                    break;
                case 2:
                    menu.Menu = AskText("New menu type", menu.Menu);
                    break;
                case 3:
                    menu.Category = AskText("New category", menu.Category);
                    break;
                case 4:
                    menu.UnitPrice = AskPrice(menu.UnitPrice);
                    break;
                case 5:
                    menu.Adult = !menu.Adult;
                    break;
                case 6:
                    MenuLogic.Update(menu);
                    return;
            }
        }
    }

    private static string AskText(string label, string currentValue)
    {
        Console.Write($"{label} (Enter keeps '{currentValue}'): ");
        string value = Console.ReadLine()?.Trim() ?? string.Empty;
        return string.IsNullOrWhiteSpace(value) ? currentValue : value;
    }

    private static double AskPrice(double currentValue)
    {
        while (true)
        {
            Console.Write($"New price (Enter keeps {currentValue:F2}): ");
            string value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value)) return currentValue;

            value = value.Replace(',', '.');
            if (double.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double price) && price >= 0)
                return price;

            Console.WriteLine("Invalid price. Enter a positive number, for example 12.50.");
        }
    }
}
