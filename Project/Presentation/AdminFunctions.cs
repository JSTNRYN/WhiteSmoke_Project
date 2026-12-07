public static class AdminFunctions
{
    private static readonly string[] _adminMenuOptions = ["Manage Menu Items", "View and edit the floor plan", "View and manage customers", "View and edit reservations", "Delete Customer", "Back to main menu"];
    
    public static bool ShowCustomers()
    {
        List<UserModel> customers = new List<UserModel>();
        foreach (UserModel user in UserLogic.GetAllCustomers_ExceptPassword())
        {
            if (user != null && user.Id != UserLogic.CurrentAccount.Id)
            {
                customers.Add(user);
            }
        }

        Console.Clear();
        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            Console.WriteLine("Press any key to return to the admin menu...");
            Console.ReadKey();
            return false;
        }

        Console.WriteLine($"List of Customers (Amount: {customers.Count}):");
        foreach (UserModel customer in customers)
        {
            Console.WriteLine($"ID: {customer.Id}");
            Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}");
            Console.WriteLine($"Email: {customer.EmailAddress}");
            Console.WriteLine($"Phone Number: {customer.PhoneNumber}");
            Console.WriteLine("-----------------------------");
        }
        return true;
    }

    public static UserModel SelectCustomer()
    {
        if (!ShowCustomers())
        {
            return null;
        }

        Console.WriteLine("Enter the ID of the customer you want to choose, or type 'q' to return to the main menu:");
        string input = Console.ReadLine();
        if (input.ToLower() == "q")
        {
            return null;
        }

        if (int.TryParse(input, out int customerId))
        {
            UserModel customer = UserLogic.GetCustomerById(customerId);

            if (customer == null || customerId == UserLogic.CurrentAccount.Id)
            {
                Console.Clear();
                Console.WriteLine("No customer found with the provided ID.");
                Console.WriteLine("Press any key to return...");
                Console.ReadKey();
                return null;
            }

            Console.Clear();
            return customer;
        }

        Console.WriteLine("Invalid input.");
        Console.WriteLine("Press any key to return...");
        Console.ReadKey();
        return null;
    }

    public static void EditCustomers()
    {
        UserModel customer = SelectCustomer();
        if (customer != null)
        {
            EditCustomer(customer);
        }
    }

    private static void EditCustomer(UserModel customer)
    {
        while (true)
        {
            Console.WriteLine($"Editing Customer: {customer.FirstName} {customer.LastName}");
            Console.WriteLine("1. Update First Name");
            Console.WriteLine("2. Update Last Name");
            Console.WriteLine("3. Update Email");
            Console.WriteLine("4. Update Phone Number");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            string option = Console.ReadLine();

            if (option == "1")
            {
                Console.Write("Enter new first name: ");
                string newFirstName = Console.ReadLine();
                while (!UserLogic.ValidateName(newFirstName))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid name. It must be at least 2 characters. Please try again.");
                    Console.Write("Enter new first name: ");
                    newFirstName = Console.ReadLine();
                }
                UserLogic.UpdateFirstName(customer, newFirstName.Trim());
                Console.WriteLine("First name updated successfully.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else if (option == "2")
            {
                Console.Write("Enter new last name: ");
                string newLastName = Console.ReadLine();
                while (!UserLogic.ValidateName(newLastName))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid name. It must be at least 2 characters. Please try again.");
                    Console.Write("Enter new last name: ");
                    newLastName = Console.ReadLine();
                }
                UserLogic.UpdateLastName(customer, newLastName.Trim());
                Console.WriteLine("Last name updated successfully.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else if (option == "3")
            {
                Console.Write("Enter new email: ");
                string newEmail = Console.ReadLine();
                while (!UserLogic.ValidateEmail(newEmail))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid email format or email already in use. Please try again.");
                    Console.Write("Enter new email: ");
                    newEmail = Console.ReadLine();
                }
                UserLogic.UpdateEmail(customer, newEmail.Trim());
                Console.WriteLine("Email successfully updated.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else if (option == "4")
            {
                Console.Write("Enter new phone number: ");
                string newPhoneNumber = Console.ReadLine();
                while (!UserLogic.ValidatePhoneNumber(newPhoneNumber))
                {
                    Console.Clear();
                    Console.WriteLine("Invalid phone number (optional leading +). Please try again.");
                    Console.Write("Enter new phone number: ");
                    newPhoneNumber = Console.ReadLine();
                }
                UserLogic.UpdatePhoneNumber(customer, newPhoneNumber.Trim());
                Console.WriteLine("Phone number updated successfully.");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            else if (option == "5")
            {
                return;
            }
            else
            {
                Console.WriteLine("Invalid option. Please choose 1 to 5.");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    public static void DeleteCustomer()
    {
        UserModel customer = SelectCustomer();
        if (customer != null)
        {
            if (UserLogic.HasReservations(customer))
            {
                Console.WriteLine("This customer's account has existing reservations. Deleting their account will also delete their reservations.");
            }
            Console.WriteLine($"Deleting this customer's account will remove all their data, Are you sure you want to delete the customer's account: {customer.FirstName} {customer.LastName}? (y/n): ");

            string confirmation = Console.ReadLine()?.Trim().ToLower();
            if(confirmation == null)
            {
                Console.WriteLine("Invalid input. Deletion cancelled.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
                return;
            }
            if (confirmation.ToLower() == "y")
            {
                UserLogic.DeleteCustomer(customer);
                Console.WriteLine("Customer deleted successfully.");
                Console.WriteLine("Press any key to continue...");
            }
            else if (confirmation.ToLower() == "n")
            {
                Console.WriteLine("Deletion cancelled.");
                Console.WriteLine("Press any key to continue...");
            }
            else
            {
                Console.WriteLine("Invalid input. Deletion cancelled.");
                Console.WriteLine("Press any key to continue...");
            }
            Console.ReadKey();
            Console.Clear();
        }
    }
    public static void ShowReservations()
    {
        while (true)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            List<ReservationModel> reservations = ReservationLogic.GetAll();

            if (reservations.Count == 0)
            {
                Console.WriteLine("No reservations found.");
                Console.WriteLine("Press Enter to return...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("=== ALL RESERVATIONS ===");
            Console.WriteLine("========================\n");
            Console.WriteLine("Select a reservation you want to view/edit:\n");

            List<string> options = new List<string>();
            foreach (ReservationModel res in reservations)
            {
                options.Add($"Reservation #{res.Id} - {res.Date} ({res.TimeSlot}) - {res.PartySize}p - {GetSeatingDescription(res)}");
            }
            options.Add("Back to admin menu");

            int selectedIndex = Menu.InteractiveMenu(options.ToArray());

            if (selectedIndex == options.Count - 1)
            {
                return;
            }

            ReservationModel selectedReservation = reservations[selectedIndex];
            EditReservation(selectedReservation);
        }
    }

    public static void EditReservation(ReservationModel reservation)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== EDITING RESERVATION #{reservation.Id} ===\n");
            Console.WriteLine("Select an option you want to change:\n");

            string[] options = [
                $"Date:       {reservation.Date}",
                $"Time:       {reservation.TimeSlot}",
                $"Guests:     {reservation.PartySize}",
                $"Seating:    {GetSeatingDescription(reservation)}",
                "Cancel this reservation (Delete)",
                "Return to reservation list"
            ];

            int choice = Menu.InteractiveMenu(options);

            switch (choice)
            {
                case 0: 
                    Console.Clear();
                    Console.WriteLine($"Current date: {reservation.Date}");
                    Console.Write("Enter new date (dd-MM-yyyy): ");
                    string newDate = Console.ReadLine() ?? string.Empty;
                    if (!ReservationLogic.IsValidDateFormat(newDate) || !ReservationLogic.IsValidateDate(newDate))
                    {
                        Console.WriteLine("\nInvalid date! Changes not saved.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    if (!IsCurrentTableValid(reservation, newDate, (int)reservation.PartySize, reservation.TimeSlot))
                    {
                        Console.WriteLine("\nYour current table is already reserved on this date. Changes not saved.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    reservation.Date = newDate;
                    ReservationLogic.Update(reservation);
                    Console.WriteLine("\nDate updated successfully! Press any key...");
                    Console.ReadKey(true);
                    break;

                case 1:
                    Console.Clear();
                    Console.WriteLine($"Current time: {reservation.TimeSlot}\nChoose new time slot:\n");
                    string[] timeSlots = ["5:00 PM", "9:30 PM"];
                    int timeChoice = Menu.InteractiveMenu(timeSlots);
                    string newTime = timeSlots[timeChoice];
                    if (!IsCurrentTableValid(reservation, reservation.Date, (int)reservation.PartySize, newTime))
                    {
                        Console.WriteLine("\nYour current table is already reserved at this time. Changes not saved.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    reservation.TimeSlot = newTime;
                    ReservationLogic.Update(reservation);
                    Console.WriteLine("\nTime updated successfully! Press any key...");
                    Console.ReadKey(true);
                    break;

                case 2: 
                    Console.Clear();
                    Console.WriteLine($"Current guests: {reservation.PartySize}");
                    Console.Write("Enter new number of guests (1-6): ");
                    if (!int.TryParse(Console.ReadLine(), out int guests) || !SeatCount.WithinRange(guests))
                    {
                        Console.WriteLine("\nInvalid number of guests! Must be between 1 and 6.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    long previousPartySize = reservation.PartySize;
                    string? previousHotSeatIds = reservation.HotSeatIDs;
                    if (reservation.TableId.HasValue && !IsCurrentTableValid(reservation, reservation.Date, guests, reservation.TimeSlot))
                    {
                        Console.WriteLine("\nYour current table is unavailable or too small for this group. Changes not saved.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    if (!reservation.TableId.HasValue)
                    {
                        List<int> currentSeats = ReservationLogic.ParseHotSeatIds(reservation.HotSeatIDs);
                        if (guests > currentSeats.Count)
                        {
                            int extraCount = guests - currentSeats.Count;
                            List<int>? newSeats = ChooseHotSeats(reservation, extraCount, currentSeats);
                            if (newSeats == null) continue;
                            reservation.HotSeatIDs = string.Join(",", currentSeats.Concat(newSeats).OrderBy(seat => seat));
                        }
                        else if (guests < currentSeats.Count)
                        {
                            reservation.HotSeatIDs = string.Join(",", currentSeats.Take(guests));
                        }
                    }
                    reservation.PartySize = guests;
                    if (!ReservationLogic.Update(reservation))
                    {
                        reservation.PartySize = previousPartySize;
                        reservation.HotSeatIDs = previousHotSeatIds;
                        Console.WriteLine("\nCould not save the reservation changes.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }
                    Console.WriteLine($"\nReservation updated: {reservation.PartySize} guests, {GetSeatingDescription(reservation)}. Press any key...");
                    Console.ReadKey(true);
                    break;

                case 3: 
                    Console.Clear();
                    Console.WriteLine($"Current seating: {GetSeatingDescription(reservation)}");
                    if (!ChooseSeating(reservation))
                    {
                        Console.WriteLine("\nInvalid or unavailable seating. No changes saved.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                        continue;
                    }

                    ReservationLogic.Update(reservation);
                    Console.WriteLine($"\nSeating updated: {GetSeatingDescription(reservation)}. Press any key...");
                    Console.ReadKey(true);
                    break;

                case 4: 
                    Console.Clear();
                    Console.WriteLine($"Reservation details to cancel:");
                    Console.WriteLine($"Date: {reservation.Date} | Time: {reservation.TimeSlot} | Guests: {reservation.PartySize} | Seating: {GetSeatingDescription(reservation)}");
                    Console.Write("\nAre you sure you want to cancel/delete this reservation? (yes/no): ");
                    string? confirm = Console.ReadLine()?.Trim().ToLower();
                    if (confirm == "yes" || confirm == "y")
                    {
                        ReservationLogic.Delete(reservation.Id);
                        Console.WriteLine("\nReservation cancelled successfully! Press any key...");
                        Console.ReadKey(true);
                        return;
                    }
                    break;

                case 5: // Return
                    return;
            }
        }
    }

    private static bool IsCurrentTableValid(ReservationModel reservation, string date, int partySize, string time)
    {
        if (!reservation.TableId.HasValue)
        {
            List<int> selectedSeats = ReservationLogic.ParseHotSeatIds(reservation.HotSeatIDs);
            if (selectedSeats.Count < partySize) return false;
            List<int> reservedSeats = ReservationLogic.GetReservedHotSeatIds(date, time, reservation.Id);
            return !selectedSeats.Take(partySize).Intersect(reservedSeats).Any();
        }

        if (date == reservation.Date && time == reservation.TimeSlot)
        {
            TableModel? currentTable = TableLogic.GetTableById((int)reservation.TableId.Value);
            return currentTable != null && currentTable.Capacity >= partySize;
        }
        return ReservationLogic.GetAvailableTables(date, partySize, time).Any(t => t.Id == reservation.TableId.Value);
    }

    private static List<int>? ChooseHotSeats(ReservationModel reservation, int count, IEnumerable<int>? seatsToKeep = null)
    {
        List<int> reserved = ReservationLogic.GetReservedHotSeatIds(reservation.Date, reservation.TimeSlot, reservation.Id);
        List<int> keptSeats = seatsToKeep?.ToList() ?? new List<int>();
        List<int> available = Enumerable.Range(1, FloorPlanUI.HotSeatCount).Except(reserved).Except(keptSeats).ToList();
        if (available.Count < count)
        {
            Console.WriteLine("Not enough hot seats are available for this group.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return null;
        }

        List<TableModel> tables = TableLogic.GetAllTables();
        List<long> reservedTables = ReservationLogic.GetReservedTableIds(reservation, reservation.Id);
        List<long> unavailableTables = tables
            .Where(table => table.Capacity < count || reservedTables.Contains(table.Id))
            .Select(table => (long)table.Id)
            .ToList();
        Console.Clear();
        Console.WriteLine($"Choose {count} {(keptSeats.Count > 0 ? "additional " : "")}hot seats for {reservation.Date} at {reservation.TimeSlot}:");
        FloorPlanUI.DrawReservationFloorPlan(tables, unavailableTables, reserved.Concat(keptSeats).ToList());
        Console.WriteLine("Green = available; red = unavailable.");
        if (keptSeats.Count > 0)
            Console.WriteLine("Keeping: " + string.Join(", ", keptSeats.Select(id => $"H{id}")));
        Console.WriteLine("Available hot seats: " + string.Join(", ", available.Select(id => $"H{id}")));
        Console.WriteLine($"Enter {count} hot seats, for example H5,H6:");
        string[] input = (Console.ReadLine() ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (input.Length != count || input.Any(value => !int.TryParse(value.Trim().TrimStart('H', 'h'), out _)))
        {
            Console.WriteLine("Enter exactly the required number of available hot seats.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return null;
        }

        List<int> seats = input.Select(value => int.Parse(value.Trim().TrimStart('H', 'h'))).ToList();
        if (seats.Distinct().Count() != count || seats.Any(seat => !available.Contains(seat)))
        {
            Console.WriteLine("Those hot seats are not available. No changes saved.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return null;
        }

        return seats.OrderBy(seat => seat).ToList();
    }

    private static bool ChooseSeating(ReservationModel reservation)
    {
        List<TableModel> tables = TableLogic.GetAllTables();
        List<long> reservedTables = ReservationLogic.GetReservedTableIds(reservation, reservation.Id);
        List<long> unavailableTables = tables
            .Where(table => table.Capacity < reservation.PartySize || reservedTables.Contains(table.Id))
            .Select(table => (long)table.Id)
            .ToList();
        List<int> reservedSeats = ReservationLogic.GetReservedHotSeatIds(reservation.Date, reservation.TimeSlot, reservation.Id);

        FloorPlanUI.DrawReservationFloorPlan(tables, unavailableTables, reservedSeats);
        Console.WriteLine("Green = available; red = unavailable.");
        Console.WriteLine("Enter T2 for table 2, or H1,H2 to choose one hot seat per guest.");
        Console.Write("Seating: ");
        string choice = (Console.ReadLine() ?? string.Empty).Trim();

        if (choice.StartsWith("T", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(choice[1..], out int tableId)
            && tables.Any(table => table.Id == tableId && table.Capacity >= reservation.PartySize && !reservedTables.Contains(table.Id)))
        {
            reservation.TableId = tableId;
            reservation.HotSeatIDs = null;
            return true;
        }

        string[] seatValues = choice.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (seatValues.Length == reservation.PartySize
            && seatValues.All(value => value.StartsWith("H", StringComparison.OrdinalIgnoreCase) && int.TryParse(value[1..], out _)))
        {
            List<int> seats = seatValues.Select(value => int.Parse(value[1..])).ToList();
            if (seats.Distinct().Count() == seats.Count && seats.All(seat => seat >= 1 && seat <= FloorPlanUI.HotSeatCount && !reservedSeats.Contains(seat)))
            {
                reservation.TableId = null;
                reservation.HotSeatIDs = string.Join(",", seats.OrderBy(seat => seat));
                return true;
            }
        }

        return false;
    }

    private static string GetSeatingDescription(ReservationModel reservation)
    {
        if (reservation.TableId.HasValue) return $"Table #{reservation.TableId.Value}";
        return "Hot seats " + string.Join(", ", ReservationLogic.ParseHotSeatIds(reservation.HotSeatIDs).Select(id => $"H{id}"));
    }

    public static void AdminMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("ADMIN MENU\n");

            int choice = Menu.InteractiveMenu(_adminMenuOptions);
            switch (choice)
            {
                case 0:
                    MenuView.ShowMenu();
                    break;
                case 1:
                    FloorPlanUI.Show();
                    break;
                case 2:
                    EditCustomers();
                    break;
                case 3:
                    ShowReservations();
                    break;
                case 4:
                    DeleteCustomer();
                    return;
                case 5:
                    return;
            }
        }
    }
}
