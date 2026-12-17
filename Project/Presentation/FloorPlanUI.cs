public static class FloorPlanUI
{
    public const int HotSeatCount = 10;

    public static void DrawFloorPlan()
    {
        DrawRoomLayout();
        Console.WriteLine("TABLES & DINING");
        DrawTableRows(TableLogic.GetAllTables());
    }

    public static void DrawReservationFloorPlan(List<TableModel> reservationTables, List<long> reservedTableIds, List<int>? reservedHotSeatIds = null)
    {
        DrawRoomLayout();
        Console.WriteLine("TABLES & DINING - choose by table number");
        DrawTableRows(reservationTables, reservedTableIds, reservedHotSeatIds);
    }

    private static void DrawRoomLayout()
    {
        Console.WriteLine("============================================================");
        Console.WriteLine("                     WHITE SMOKE                            ");
        Console.WriteLine("             Wijnhaven 107, Rotterdam                       ");
        Console.WriteLine("============================================================");
        Console.WriteLine("                 ENTRANCE / RECEPTION                       ");
    }

    private static void DrawTableRows(List<TableModel> tables, List<long>? reservedTableIds = null, List<int>? reservedHotSeatIds = null)
    {
        DrawLeftSide(reservedHotSeatIds);
        Console.WriteLine();
        DrawTables(tables, reservedTableIds);
    }

    private static void DrawLeftSide(List<int>? reservedHotSeatIds)
    {
        Console.WriteLine("+-------------------------+");
        Console.WriteLine("|           BAR           |");
        Console.WriteLine("| B1 B2 B3 B4 B5 B6 B7 B8 |");
        Console.WriteLine("+-------------------------+");
        Console.WriteLine("|        HOT SEATS        |");
        WriteHotSeatLine("H1 H2 H3", 25, reservedHotSeatIds);
        Console.WriteLine("|       +---------+       |");
        WriteHotSeatLine("H4   | KITCHEN |   H5", 25, reservedHotSeatIds);
        WriteHotSeatLine("H6   |         |   H7", 25, reservedHotSeatIds);
        Console.WriteLine("|       +---------+       |");
        WriteHotSeatLine("H8 H9 H10", 25, reservedHotSeatIds);
        Console.WriteLine("+-------------------------+");
        Console.WriteLine("|        RESTROOMS        |");
        Console.WriteLine("|  Women  Men  Accessible |");
        Console.WriteLine("+-------------------------+");
    }

    private static void WriteHotSeatLine(string content, int innerWidth, List<int>? reservedHotSeatIds)
    {
        int padding = Math.Max(0, (innerWidth - content.Length) / 2);
        Console.Write("|" + new string(' ', padding));

        string[] parts = content.Split(' ');
        for (int i = 0; i < parts.Length; i++)
        {
            string part = parts[i];
            if (part.StartsWith("H") && int.TryParse(part.Substring(1), out int seatId) && reservedHotSeatIds != null)
            {
                Console.ForegroundColor = reservedHotSeatIds.Contains(seatId) ? ConsoleColor.Red : ConsoleColor.Green;
                Console.Write(part);
                Console.ResetColor();
            }
            else
            {
                Console.Write(part);
            }

            if (i < parts.Length) Console.Write(" ");
        }

        int rightPadding = Math.Max(0, innerWidth - padding - content.Length);
        Console.WriteLine(new string(' ', rightPadding) + "|");
    }

    private static void DrawTables(List<TableModel> tables, List<long>? reservedTableIds)
    {
        const int columns = 3;
        const int cellWidth = 16;
        string border = "+----------------+----------------+----------------+";

        Console.WriteLine(border);
        for (int i = 0; i < tables.Count; i += columns)
        {
            Console.Write("|");
            for (int col = 0; col < columns; col++)
            {
                if (i + col < tables.Count)
                {
                    TableModel table = tables[i + col];
                    string label = $"[T{table.Id}: {table.Capacity}p]";
                    if (reservedTableIds != null)
                    {
                        Console.ForegroundColor = reservedTableIds.Contains(table.Id) ? ConsoleColor.Red : ConsoleColor.Green;
                    }
                    Console.Write(Center(label, cellWidth));
                    Console.ResetColor();
                }
                else
                {
                    Console.Write(Center("[ empty ]", cellWidth));
                }
                Console.Write("|");
            }
            Console.WriteLine();
            Console.WriteLine(border);
        }
    }

    private static string Center(string text, int width)
    {
        if (text.Length >= width) return text;
        int left = (width - text.Length) / 2;
        return new string(' ', left) + text + new string(' ', width - text.Length - left);
    }
}
