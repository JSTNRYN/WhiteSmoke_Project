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
        string? password = UserLogin.InterceptPassword();
        if(password == null || !UserLogic.CheckPassword(currentUser, password))
        {
            Console.WriteLine("Incorrect password. Account deletion aborted.");
            Console.ReadKey();
            return;
        }

        if (UserLogic.HasReservations(currentUser))
        {
            Console.WriteLine("This customer has existing reservations. Deleting this customer will also delete their reservations.");
        }
        Console.WriteLine($"Are you sure you want to delete the customer: {currentUser.FirstName} {currentUser.LastName}? (y/n): ");

        string confirmation = Console.ReadLine()?.Trim().ToLower();
        if(confirmation == null)
        {
            Console.WriteLine("Invalid input. Deletion cancelled.");
            Console.ReadKey();
            Console.Clear();
            return;
        }
        if (confirmation.ToLower() == "y")
        {
            UserLogic.DeleteCustomer(currentUser);
            Console.WriteLine("Customer deleted successfully.");
            UserLogic.Logout();
        }
        else if (confirmation.ToLower() == "n")
        {
            Console.WriteLine("Deletion cancelled.");
        }
        else
        {
            Console.WriteLine("Invalid input. Deletion cancelled.");
        }
        Console.ReadKey();
        Console.Clear();
    }
}   