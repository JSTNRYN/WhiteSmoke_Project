public static class MenuView
{
    public static void ShowMenu()
    {
        while (true)
        {
            List<MenuItemModel> menuItems = MenuLogic.GetMenuItemsForDisplay();
            if (!Console.IsOutputRedirected) Console.Clear();
            PrintItems(menuItems, isAdmin: true);
            Console.WriteLine("Enter a menu item ID to show/hide it, or type 'back'.");
            string input = Console.ReadLine() ?? string.Empty;
            if (input.Equals("back", StringComparison.OrdinalIgnoreCase)) return;

            if (!int.TryParse(input, out int id) || menuItems.FirstOrDefault(item => item.Id == id) is not { } item)
            {
                Console.WriteLine("Menu item not found. Press Enter to continue...");
                Console.ReadLine();
                continue;
            }

            item.IsViewable = !item.IsViewable;
            MenuLogic.Update(item);
        }
    }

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
            if (isAdmin) Console.WriteLine($"  {(item.IsViewable ? "Visible" : "Hidden")}");
            Console.WriteLine();
            Console.ResetColor();
        }
    }
}
