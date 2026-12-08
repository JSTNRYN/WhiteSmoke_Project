using System.Globalization;

public static class MakeReservation
{
    private static readonly string _dateFormat = "dd-MM-yyyy";
    private static readonly string _toCancel = "You can cancel by entering 'cancel'.";
    private static readonly string _cancelled = "Process canceled, you can try again.";

    public static void Start()
    {
        string dateInput;
        TimeSpan chosenSlot;
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Enter the date for your reservation ({_dateFormat}):");
            Console.WriteLine(_toCancel);
            dateInput = Console.ReadLine() ?? string.Empty;
            if (IsCancel(dateInput)) { Console.WriteLine(_cancelled); return; }
            while (!ReservationLogic.IsValidDateFormat(dateInput) || !ReservationLogic.IsValidateDate(dateInput))
            {
                Console.Clear();
                if (!ReservationLogic.IsValidDateFormat(dateInput))
                {
                    Console.WriteLine($"Invalid date format. Please enter the date in {_dateFormat} format:");
                }
                else
                {
                    Console.WriteLine("You cannot make a reservation that is in the past or more than a year!");
                    Console.WriteLine($"Enter the date for your reservation ({_dateFormat}):");
                }
                dateInput = Console.ReadLine() ?? string.Empty;
                if (IsCancel(dateInput)) { Console.WriteLine(_cancelled); return; }
            }
            DateTime date = DateTime.ParseExact(dateInput, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            List<TimeSpan> slots = ReservationLogic.GetTimeSlots(date);
            if (slots.Count == 0)
            {
                Console.WriteLine("The restaurant is closed on that day. Please choose another date.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey(true);
                continue;
            }

            Console.Clear();
            Console.WriteLine($"Time Slots for {dateInput}");
            Console.WriteLine("Use the up/down arrow keys and press Enter to select.\n");

            string[] options = slots.Select(FormatSlot).Append("Back").ToArray();
            int choice = Menu.InteractiveMenu(options);
            if (choice == options.Length - 1) continue;

            chosenSlot = slots[choice];
            break;
        }

        string timeInput = FormatSlot(chosenSlot);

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
            if (IsCancel(partySizeInput)) { Console.WriteLine(_cancelled); return; }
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
            if (IsCancel(tableInput)) { Console.WriteLine(_cancelled); return; }
            if (!int.TryParse(tableInput, out int selectedId))
            {
                Console.WriteLine("You must pick a table number.");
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

        List<OrderLineModel>? orderLines = OrderView.AskForOrder();
        if (orderLines == null) { Console.WriteLine("Reservation cancelled."); return; }
        Conformation(new ReservationModel
        {
            Date = dateInput,
            TimeSlot = timeInput,
            PartySize = partySize,
            TableId = selectedTable.Id
        }, orderLines);
    }

    public static void Conformation(ReservationModel reservation, List<OrderLineModel> orderLines)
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
                if (!PayReservation(reservation, orderLines))
                {
                    Conformation(reservation, orderLines);
                    return;
                }
                else
                {
                    Console.WriteLine($"\nReservation successfully made for {reservation.PartySize} guests on {reservation.Date} at {reservation.TimeSlot}.");
                    Console.WriteLine("Press any key to return to the menu...");
                    Console.ReadKey(true);
                    return;
                }
            }

            Console.WriteLine("Invalid input! Only 'yes' or 'no' are allowed.");
        }
    }
    private static string FormatSlot(TimeSpan start) =>
        $"{start:hh\\:mm} - {start + TimeSpan.FromHours(2):hh\\:mm}";

    private static bool IsCancel(string input)
    {
        return input.Equals("cancel", StringComparison.OrdinalIgnoreCase);
    }

    private static void PrintCancelled()
    {
        Console.WriteLine("Process canceled, you can try again.");
    }

    private static bool PayReservation(ReservationModel reservation, List<OrderLineModel> orderLines)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Please input your dutch IBAN account number");
            Console.WriteLine(_toCancel);
            string IBANInput = Console.ReadLine() ?? string.Empty;

            if (IBANInput.ToLower().Equals("cancel"))
            {
                Console.WriteLine();
                return false;
            }

            if (!ReservationLogic.IBANLandCodeCheck(IBANInput))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a Dutch IBAN account number.");
                Console.ResetColor();
                Thread.Sleep(2000);
                continue;
            }

            if (!ReservationLogic.IBANLength(IBANInput))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Please enter a IBAN account number of exactly 18 characters");
                Console.ResetColor();
                Thread.Sleep(2000);
                continue;
            }

            if (!ReservationLogic.IBANBankCode(IBANInput))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Only ING, ABN AMBRO & Rabobank are accepted currently");
                Console.ResetColor();
                Thread.Sleep(2000);
                continue;
            }

            if (!ReservationLogic.IBANValidate(IBANInput))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid IBAN account number");
                Console.ResetColor();
                Thread.Sleep(2000);
                continue;
            }
            else
            {
                long reservationId = ReservationLogic.Write(reservation);
                reservation.Id = reservationId;

                if (orderLines.Count > 0)
                {
                    OrderLogic.Save(reservationId, orderLines);
                }

                return true;
            }
        }
    }
}