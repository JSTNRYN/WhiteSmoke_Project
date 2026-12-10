public static class CustomerFunctions
{
    public static void DeleteAccount()
    {
        UserModel? currentUser = UserLogic.CurrentAccount;
        if (currentUser == null)
        {
            Console.WriteLine("No user is currently logged in.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }
        if (currentUser.Role == "Admin")
        {
            Console.WriteLine("Admin accounts cannot be deleted through this function.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            return;
        }

        bool hasReservations = ReservationLogic.GetWithUserID(currentUser.Id).Count > 0;
        Console.WriteLine("Enter your password to confirm account deletion: ");
        string? password = UserLogin.InterceptPassword();
        if(password == null || !UserLogic.CheckPassword(currentUser, password))
        {
            Console.WriteLine("Incorrect password. Account deletion aborted.");
            Console.ReadKey();
            return;
        }

        if (UserLogic.HasReservations(currentUser))
        {
            Console.Clear();
            Console.WriteLine("You Have Existing Reservations. Deleting your account will delete all you data, including your reservations. And you will not be able to recover it.");
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Deleting your account will remove all your data. And you will not be able to recover it.");
        }
        Console.WriteLine($"Are you sure you want to delete your account: {currentUser.FirstName} {currentUser.LastName}? (y/n): ");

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
            UserLogic.DeleteCustomer(currentUser);
            Console.WriteLine("Customer deleted successfully.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.Clear();
            UserLogic.Logout();
            Menu.Start();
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