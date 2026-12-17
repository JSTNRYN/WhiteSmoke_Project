public static class AdminFunctions
{
    private static readonly string[] _adminMenuOptions = ["Manage Menu Items", "View and edit the floor plan", "View and manage customers", "View and edit reservations", "Back to main menu"];
    
    public static UserModel SelectCustomer()
    {
        List<UserModel> customers = UserLogic.GetCustomers();

        if (customers.Count == 0)
        {
            Console.WriteLine("No customers found.");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
            return null;
        }
        int index = 0;
        while (true)
        {
            Console.Clear();
            UserModel customer = customers[index];
            Console.WriteLine($"Customer {index + 1} of {customers.Count}\n");
            Console.WriteLine($"ID: {customer.Id}");
            Console.WriteLine($"Name: {customer.FirstName} {customer.LastName}");
            Console.WriteLine($"Email: {customer.EmailAddress}");
            Console.WriteLine($"Phone Number: {customer.PhoneNumber}");
            Console.WriteLine();

            string[] options = [
                "Search customer",
                $"Edit this customer",
                $"Delete this customer",
                "Next customer",
                "Previous customer",
                "Back to admin menu"
            ];

            int choice = Menu.InteractiveMenu(options);
            switch (choice)
            {
                case 0:
                    List<UserModel>? found = SearchCustomers();
                    if (found != null)
                    {

                        customers = found;
                        index = 0;
                    }
                    break;
                case 1:
                    Console.Clear();
                    EditUserDetails(customer);
                    break;
                case 2:
                    Console.Clear();
                    if (DeleteCustomer(customer))
                    {
                        customers.RemoveAt(index);
                        if (customers.Count == 0)
                        {
                            Console.WriteLine("No more customers found.");
                            Console.WriteLine("Press any key to return...");
                            Console.ReadKey();
                            return null;
                        }
                        index = index % customers.Count;
                    }
                    break;
                case 3:
                    index = (index + 1) % customers.Count;
                    break;
                case 4:
                    index = (index - 1 + customers.Count) % customers.Count;
                    break;
                case 5:
                    return null;
            }
        }
    
    }

    private static List<UserModel>? SearchCustomers()
    {
        Console.Clear();
        Console.Write("Enter a search term (first name, last name, or email): ");
        string searchTerm = Console.ReadLine()?.Trim();

        if (searchTerm == string.Empty)
        {
            return UserLogic.GetCustomers();
        }

        List<UserModel> matches = new List<UserModel>();
        foreach (UserModel user in UserLogic.SearchCustomers(searchTerm))
        {
            if (user != null && user.Id != UserLogic.CurrentAccount.Id)
            {
                matches.Add(user);
    
            }
        }

        if (matches.Count == 0)
        {
            Console.WriteLine("No customers found matching the search term.");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey();
            return null;
        }

        return matches;
    }





    private static void EditUserDetails(UserModel user)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Choose what you want to change. Every change is saved right away.");

            string currentDob = $"{user.DateOfBirth:dd-MM-yyyy}";
            string[] options =
            [
                $"First name: {user.FirstName}",
                $"Last name: {user.LastName}",
                $"Email address: {user.EmailAddress.ToLower()}",
                $"Date of birth (DD-MM-YYYY): {currentDob}",
                $"Phone number: {user.PhoneNumber}",
                "Back"
            ];

            switch (Menu.InteractiveMenu(options))
            {
                case 0:
                    string firstName = Menu.AskNewName("first name", user.FirstName);
                    if (Menu.ConfirmChange("first name", user.FirstName, firstName)) UserLogic.UpdateFirstName(user, firstName);
                    break;
                case 1:
                    string lastName = Menu.AskNewName("last name", user.LastName);
                    if (Menu.ConfirmChange("last name", user.LastName, lastName)) UserLogic.UpdateLastName(user, lastName);
                    break;
                case 2:
                    string email = Menu.AskNewEmail(user.EmailAddress);
                    if (Menu.ConfirmChange("email", user.EmailAddress, email)) UserLogic.UpdateEmail(user, email);
                    break;
                case 3:
                    string dob = Menu.AskNewDob(user, currentDob);
                    if (Menu.ConfirmChange("date of birth", currentDob, dob)) UserLogic.UpdateDob(user, dob);
                    break;
                case 4:
                    string phone = Menu.AskNewPhoneNumber(user.PhoneNumber);
                    if (Menu.ConfirmChange("phone number", user.PhoneNumber, phone)) UserLogic.UpdatePhoneNumber(user, phone);
                    break;
                case 5:
                    return;
            }
        }
    }

    public static bool DeleteCustomer(UserModel customer)
    {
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


            }
            if (confirmation.ToLower() == "y")
            {
                UserLogic.DeleteCustomer(customer);
                Console.WriteLine("Customer deleted successfully.");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
                return true;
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
            return false;
        }
        return false;
    }
    public static void ShowReservations()
    {

        int index = 0;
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

            ReservationModel Reservation = reservations[index];
            Console.WriteLine("=== ALL RESERVATIONS ===");
            Console.WriteLine("========================\n");
            Console.WriteLine($"Reservation {index + 1} of {reservations.Count}\n");
            Console.WriteLine($"ID: {Reservation.Id}");
            Console.WriteLine($"Customer: {UserLogic.GetCustomerById(Reservation.UserId)?.FirstName ?? "Unknown"} {UserLogic.GetCustomerById(Reservation.UserId)?.LastName ?? "Unknown"}");
            Console.WriteLine($"Date: {Reservation.Date}");
            Console.WriteLine($"Time: {Reservation.TimeSlot}");
            Console.WriteLine($"Guests: {Reservation.PartySize}");
            Console.WriteLine($"Seating: {GetSeatingDescription(Reservation)}");


            string[] options = [
                "Edit this reservation",
                "Next reservation",
                "Previous reservation",
                "Back to admin menu"
            ];

            int selectedIndex = Menu.InteractiveMenu(options);

            switch (selectedIndex)
            {
                case 0:
                    EditReservation(Reservation);
                    break;
                case 1:
                    index = (index + 1) % reservations.Count;
                    break;
                case 2:
                    index = (index - 1 + reservations.Count) % reservations.Count;
                    break;
                case 3:
                    return;
            }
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
                    SelectCustomer();
                    break;
                case 3:
                    ShowReservations();
                    break;
                    return;
                case 4:
                    return;
            }
        }
    }
}
