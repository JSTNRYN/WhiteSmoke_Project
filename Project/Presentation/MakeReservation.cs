public static class MakeReservation
{
    private static readonly string _dateFormat = "dd-MM-yyyy";
    private static readonly string _toCancel = "You can cancel by entering 'cancel'.";
    private static readonly string _cancelled = "Process canceled, you can try again.";

    public static void Start()
    {
        Console.Clear();
        Console.WriteLine($"Enter the date for your reservation ({_dateFormat}):");
        Console.WriteLine(_toCancel);
        string dateInput = Console.ReadLine() ?? string.Empty;
        if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        while (!ReservationLogic.IsValidDateFormat(dateInput))
        {
            Console.Clear();
            Console.WriteLine($"Invalid date format. Please enter the date in {_dateFormat} format:");
            dateInput = Console.ReadLine() ?? string.Empty;
            if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        }

        while (!ReservationLogic.IsValidateDate(dateInput))
        {
            Console.Clear();
            Console.WriteLine("You cannot make a reservation that is in the past or more than a year!");
            Console.WriteLine($"Enter the date for your reservation ({_dateFormat}):");
            dateInput = Console.ReadLine() ?? string.Empty;
            if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        }

        Console.Clear();
        Console.WriteLine("Enter the time for your reservation");
        Console.WriteLine("1) 5:00 PM");
        Console.WriteLine("2) 9:30 PM");
        Console.WriteLine(_toCancel);
        string timeInput = Console.ReadLine() ?? string.Empty;
        if (timeInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        while (timeInput is not ("1" or "2"))
        {
            Console.WriteLine("You can only pick the mentioned options!");
            timeInput = Console.ReadLine() ?? string.Empty;
            if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        }
        timeInput = timeInput == "1" ? "5:00 PM" : "9:30 PM";

        Console.Clear();
        Console.WriteLine("Enter the number of guests (1-6):");
        Console.WriteLine(_toCancel);
        string partySizeInput = Console.ReadLine() ?? string.Empty;
        if (partySizeInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
        int.TryParse(partySizeInput, out int partySize);
        while (!SeatCount.WithinRange(partySize))
        {
            Console.WriteLine("Invalid number of guests. You can only have between 1-6:");
            partySizeInput = Console.ReadLine() ?? string.Empty;
            if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
            int.TryParse(partySizeInput, out partySize);
        }

        List<TableModel> tables = ReservationLogic.GetTablesForReservation(partySize);
        if (tables.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("No tables have enough seats for this party size.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return;
        }

        ReservationModel reservation = new ReservationModel
        {
            Date = dateInput,
            TimeSlot = timeInput
        };

        List<long> reservedTableIds = ReservationLogic.GetReservedTableIds(reservation);
        List<TableModel> availableTables = tables.Where(table => !reservedTableIds.Contains(table.Id)).ToList();

        TableModel? selectedTable = null;
        while (selectedTable == null)
        {
            Console.Clear();
            Console.WriteLine($"Tables for {dateInput} at {timeInput} (party size: {partySize}):");
            FloorPlanUI.DrawReservationFloorPlan(tables, reservedTableIds);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Green = available");
            Console.ResetColor();
            Console.Write("; ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("red = already reserved.");
            Console.ResetColor();
            if (availableTables.Count == 0)
            {
                Console.WriteLine("No tables are available for this date and time.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                return;
            }
            Console.Write("Enter the table number: ");
            string tableInput = Console.ReadLine() ?? string.Empty;
            if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
            if (!int.TryParse(tableInput, out int selectedId))
            {
                Console.WriteLine("You must pick a table number.");
                if (dateInput.Equals("cancel", StringComparison.OrdinalIgnoreCase)) { Console.WriteLine(_cancelled); return; }
                continue;
            }
            selectedTable = availableTables.FirstOrDefault(table => table.Id == selectedId);
            if (selectedTable == null)
            {
                bool isReserved = reservedTableIds.Contains(selectedId);
                Console.WriteLine(isReserved
                    ? "That table is already reserved for this date and time. Choose a green table."
                    : "Table number does not exist or is too small for your party.");
            }
        }

        List<OrderLineModel>? orderLines = OrderLogic.AskForOrder();
        if (orderLines == null) { Console.WriteLine("Reservation cancelled."); return; }
        Conformation(partySize, dateInput, timeInput, selectedTable.Id, orderLines);
    }

    public static void Conformation(long partySize, string dateInput, string timeInput, long table, List<OrderLineModel> orderLines)
    {
        Console.Clear();
        Console.WriteLine("=== RESERVATION SUMMARY ===");
        Console.WriteLine($"Date:     {reservation.Date}");
        Console.WriteLine($"Time:     {reservation.TimeSlot}");
        Console.WriteLine($"Guests:   {reservation.PartySize}");
        Console.WriteLine($"Table:    #{reservation.TableId}");
        if (orderLines.Count > 0)
        {
            Console.WriteLine("Order items:");
            foreach (OrderLineModel line in orderLines)
            {
                double lineTotal = line.MenuItem.UnitPrice * line.Quantity;
                Console.WriteLine($"  {line.Quantity}x {line.MenuItem.Name,-30} EUR {lineTotal,6:F2}");
            }
        }
        Console.WriteLine($"Order total: EUR {OrderLogic.GetTotal(orderLines):F2}");
        Console.WriteLine("---------------------------");

        while (true)
        {
            Console.Write("Do you want to confirm? (yes/no): ");
            string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (input == "no" || input == "n")
            {
                PrintCancelled();
                return;
            }

            if (input == "yes" || input == "y")
            {
                long reservationId = ReservationLogic.Write(reservation);
                reservation.Id = reservationId;

                if (orderLines.Count > 0)
                {
                    OrderModel order = new OrderModel(reservationId, orderLines);
                    OrderLogic.Save(order);
                }

                Console.WriteLine($"\nReservation successfully made for {reservation.PartySize} guests on {reservation.Date} at {reservation.TimeSlot}.");
                Console.WriteLine("Press any key to return to the menu...");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine("Invalid input! Only 'yes' or 'no' are allowed.");
        }
    }

    private static bool IsCancel(string input)
    {
        return input.Equals("cancel", StringComparison.OrdinalIgnoreCase);
    }

    private static void PrintCancelled()
    {
        Console.WriteLine("Process canceled, you can try again.");
    }
}
