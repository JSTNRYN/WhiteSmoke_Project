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

        // Created by Justin, potential AI
        // ReservationModel reservation = new ReservationModel
        // {
        //     Date = dateInput,
        //     TimeSlot = timeInput
        // };

        // List<TableModel> tables = TableLogic.GetAllTables();
        // List<long> reservedTableIds = ReservationLogic.GetReservedTableIds(reservation);
        // List<TableModel> availableTables = tables
        //     .Where(table => table.Capacity >= partySize && !reservedTableIds.Contains(table.Id))
        //     .ToList();
        // List<int> reservedHotSeatIds = ReservationLogic.GetReservedHotSeatIds(dateInput, timeInput);
        // List<int> availableHotSeatIds = Enumerable.Range(1, FloorPlanUI.HotSeatCount).Except(reservedHotSeatIds).ToList();
        // List<long> unavailableTableIds = tables
        //     .Where(table => table.Capacity < partySize || reservedTableIds.Contains(table.Id))
        //     .Select(table => (long)table.Id)
        //     .ToList();
        // TableModel? selectedTable = null;
        // string? selectedHotSeatIds = null;
        // if (availableTables.Count == 0 && availableHotSeatIds.Count < partySize)
        // {
        //     Console.WriteLine("No table or hot seat combination is available for this date and time.");
        //     Console.WriteLine("Press any key to continue...");
        //     Console.ReadKey(true);
        //     return;
        // }
        // end

        // Created by Justin, potential AI
        //     while (selectedTable == null && selectedHotSeatIds == null)
        //     {
        //         Console.Clear();
        //         Console.WriteLine($"Choose seating for {dateInput} at {timeInput} ({partySize} guests):");
        //         FloorPlanUI.DrawReservationFloorPlan(tables, unavailableTableIds, reservedHotSeatIds);
        //         Console.WriteLine();
        //         Console.ForegroundColor = ConsoleColor.Green;
        //         Console.Write("Green = available");
        //         Console.ResetColor();
        //         Console.Write("; ");
        //         Console.ForegroundColor = ConsoleColor.Red;
        //         Console.WriteLine("red = unavailable.");
        //         Console.ResetColor();
        //         Console.WriteLine("Enter T2 for table 2, or H1,H2 to choose one hot seat per guest.");
        //         Console.WriteLine(_toCancel);
        //         Console.Write("Your choice: ");
        //         string input = Console.ReadLine() ?? string.Empty;
        //         if (IsCancel(input)) { Console.WriteLine(_cancelled); return; }
        //         string choice = input.Trim();

        //         if (choice.StartsWith("T", StringComparison.OrdinalIgnoreCase)
        //             && int.TryParse(choice[1..], out int tableId))
        //         {
        //             selectedTable = availableTables.FirstOrDefault(table => table.Id == tableId);
        //             if (selectedTable == null)
        //             {
        //                 Console.WriteLine("That table is unavailable, too small, or does not exist.");
        //                 PauseForRetry();
        //             }
        //             continue;
        //         }

        //         string[] seatValues = choice.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        //         if (seatValues.Length == partySize
        //             && seatValues.All(value => value.Length >= 2 && value.StartsWith("H", StringComparison.OrdinalIgnoreCase)
        //                 && int.TryParse(value[1..], out _)))
        //         {
        //             List<int> chosenSeats = seatValues.Select(value => int.Parse(value[1..])).ToList();
        //             if (chosenSeats.Distinct().Count() == partySize && chosenSeats.All(availableHotSeatIds.Contains))
        //             {
        //                 selectedHotSeatIds = string.Join(",", chosenSeats.OrderBy(id => id));
        //                 continue;
        //             }
        //             Console.WriteLine("One or more hot seats are unavailable or duplicated.");
        //             PauseForRetry();
        //             continue;
        //         }

        //         Console.WriteLine("Choose either one table (e.g. T2) or hot seats for every guest (e.g. H1,H2). Do not combine a table and hot seats.");
        //         PauseForRetry();
        //     }

        //     List<OrderLineModel>? orderLines = OrderView.AskForOrder();
        //     if (orderLines == null) { Console.WriteLine("Reservation cancelled."); return; }
        //     Conformation(new ReservationModel
        //     {
        //         Date = dateInput,
        //         TimeSlot = timeInput,
        //         PartySize = partySize,
        //         TableId = selectedTable?.Id,
        //         HotSeatIDs = selectedHotSeatIds
        //     }, orderLines);
        // end
    }

    public static void Conformation(ReservationModel reservation, List<OrderLineModel> orderLines)
    {
        Console.Clear();
        Console.WriteLine("=== RESERVATION SUMMARY ===");
        Console.WriteLine($"Date:     {reservation.Date}");
        Console.WriteLine($"Time:     {reservation.TimeSlot}");
        Console.WriteLine($"Guests:   {reservation.PartySize}");
        // Created by Justin, potential AI
        // if (reservation.TableId.HasValue) 
        //     Console.WriteLine($"Table:    #{reservation.TableId}");
        // else
        //     Console.WriteLine($"Hot seats: {string.Join(", ", ReservationLogic.ParseHotSeatIds(reservation.HotSeatIDs).Select(id => $"H{id}"))}");
        // end

        if (orderLines.Count > 0)
        {
            Console.WriteLine("Order items:");
            foreach (OrderLineModel line in orderLines)
            {
                double lineTotal = line.MenuItem.UnitPrice * line.Quantity;
                Console.WriteLine($"  {line.Quantity}x {line.MenuItem.Name,-30} EUR {lineTotal,6:F2}");
            }
        }
        // double deposit = ReservationLogic.GetDeposit(reservation);
        // double orderTotal = OrderLogic.GetTotal(orderLines);
        Console.WriteLine($"Deposit: EUR {deposit:F2}");
        Console.WriteLine($"Order total: EUR {orderTotal:F2}");
        Console.WriteLine($"Total including deposit: EUR {deposit + orderTotal:F2}");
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
    // Maakt van een begintijd 24 uur.
    // => geeft meteen het resultaat terug in plaats van met {} en return
    private static string FormatSlot(TimeSpan start) =>
        // {start:hh\\:mm} = de begintijd als uren:minuten, bijvoorbeeld 12:00
        // {start + TimeSpan.FromHours(2):hh\\:mm} = de begintijd plus 2 uur, dus de eindtijd
        $"{start:hh\\:mm} - {start + TimeSpan.FromHours(2):hh\\:mm}";

    private static bool IsCancel(string input)
    {
        return input.Equals("cancel", StringComparison.OrdinalIgnoreCase);
    }

    private static void PauseForRetry()
    {
        Console.WriteLine("Press any key to try again...");
        Console.ReadKey(true);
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
