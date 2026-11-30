public static class CustomerFunctions
{
    public static void DeleteAccount()
    {
        UserModel? currentUser = UserLogic.CurrentAccount;
        if (currentUser == null)
        {
            Console.WriteLine("No user is currently logged in.");
            Console.ReadKey();
            return;
        }
        if (currentUser.Role == "Admin")
        {
            Console.WriteLine("Admin accounts cannot be deleted through this function.");
            Console.ReadKey();
            return;
        }

        bool hasReservations = ReservationLogic.GetWithUserID(currentUser.Id).Count > 0;
        Console.WriteLine("Enter your password to confirm account deletion: ");
        string? password = Console.ReadLine();
        if(password == null || !UserLogic.CheckPassword(currentUser, password))
        {
            Console.WriteLine("Incorrect password. Account deletion aborted.");
            Console.ReadKey();
            return;
        }

        if (hasReservations)
        {
            Console.WriteLine("Your current account has existing reservations. Deleting this account will also delete the reservations.");
            Console.WriteLine($"Are you sure you want to delete the account: {currentUser.FirstName} {currentUser.LastName}? (y/n): ");
        }
        else
        {
            Console.WriteLine($"Are you sure you want to delete the account: {currentUser.FirstName} {currentUser.LastName}? (y/n): ");
        }
        string confirmation = Console.ReadLine()?.Trim().ToLower();

        if (confirmation == "y")
        {
            foreach (ReservationModel reservation in ReservationLogic.GetWithUserID(currentUser.Id))
            {
                ReservationLogic.Delete(reservation.Id);
            }

            bool success = UserLogic.DeleteCustomer(currentUser);
            if (success)
            {
                Console.WriteLine("Your account has been deleted successfully.");
                Console.ReadKey();
                UserLogic.Logout();
            }
            else
            {
                Console.WriteLine("An error occurred while trying to delete your account.");
                Console.ReadKey();
            }
        }
        else if (confirmation == "n")
        {
            Console.WriteLine("Account deletion canceled.");
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
            Console.WriteLine("Press any key to return to the menu...");
            Console.ReadKey();
        }
    }
}