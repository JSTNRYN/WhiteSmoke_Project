using Project.Presentation;

static class Menu
{
    private static readonly string[] _guestOptions = ["Log in", "Sign up", "View Menu", "About us"];
    private static readonly string[] _userOptions = ["Make a reservation", "View your reservations", "View Menu", "About us", "Edit personal details", "Log out"];
    private static readonly string[] _adminOptions = ["Make a reservation", "View your reservations", "View Menu", "About us", "Edit personal details", "Log out", "View admin menu"];

    public static void ShowRestaurantName()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        Console.WriteLine(@"
        (
        (  (         )        )        )\ )                 )
        )\))(   ' ( /( (   ( /(   (   (()/(    )         ( /(    (
        ((_)()\ )  )\()))\  )\()) ))\   /(_))  (      (   )\())  ))\
        _(())\_)()((_)(_))/ /((_) (_))    )\  '  )\ ((_\  /((_)
        \ \((_)/ /| |(_)(_) | |_ (_))   / __| _((_))  ((_)| |(_)(_))
         \ \/\/ / | ' \ | | |  _|/ -_)  \__ \| '  \()/ _ \| / / / -_)
          \_/\_/  |_||_||_| \\__|\___|  |___/|_|_|_| \___/|_\_\ \___|
");
    }

    public static void Start()
    {
        while (true)
        {
            ShowRestaurantName();

            bool loggedIn = UserLogic.IsLoggedIn();
            bool isAdmin = loggedIn && UserLogic.IsAdmin();

            if (loggedIn)
            {
                var account = UserLogic.CurrentAccount!;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Logged in as: {account.FirstName} {account.LastName}");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("You are currently not logged in.");
                Console.ResetColor();
            }

            if (isAdmin)
            {
                HandleLoggedInChoice(InteractiveMenu(_adminOptions), isAdmin);
            }
            else if (loggedIn)
            {
                HandleLoggedInChoice(InteractiveMenu(_userOptions), isAdmin);
            }
            else
            {
                HandleGuestChoice(InteractiveMenu(_guestOptions));
            }
        }
    }

    private static void HandleGuestChoice(int choice)
    {
        switch (choice)
        {
            case 0: UserLogin.Start(); break;
            case 1: UserSignUp.Start(); break;
            case 2:
                MenuView.PrintItems(MenuLogic.GetNonAdminMenuItems());

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Press Enter to return...");
                Console.ResetColor();

                Console.ReadLine();
                Console.Clear();
                break;
            case 3: About(); break;
        }
    }

    private static void HandleLoggedInChoice(int choice, bool isAdmin)
    {
        switch (choice)
        {
            case 0: MakeReservation.Start(); break;
            case 1: MyReservation.ShowReservations(UserLogic.CurrentAccount!.Id); break;
            case 2:
                MenuView.PrintItems(MenuLogic.GetNonAdminMenuItems());

                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Press Enter to return...");
                Console.ResetColor();

                Console.ReadLine();
                Console.Clear();
                break;
            case 3: About(); break;
            case 4: EditUserDetails(UserLogic.CurrentAccount!); break;
            case 5: UserLogic.Logout(); break;
            case 6 when isAdmin: AdminFunctions.AdminMenu(); break;
        }
    }

    private static void ShowFoodMenu()
    {
        MenuView.PrintItems(MenuLogic.GetNonAdminMenuItems());
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("Press Enter to return...");
        Console.ResetColor();
        Console.ReadLine();
        Console.Clear();
    }

public static void EditUserDetails(UserModel user)
{
    while (true)
    {
        ShowRestaurantName();
        Console.WriteLine("Choose what you want to change. Every change is saved right away.");

        string currentDob = $"{user.DateOfBirth:dd-MM-yyyy}";
        string[] options =
        [
            $"First name: {user.FirstName}",
            $"Last name: {user.LastName}",
            $"Email address: {user.EmailAddress.ToLower()}",
            $"Date of birth (DD-MM-YYYY): {currentDob}",
            $"Phone number: {user.PhoneNumber}",
            "Delete your account",
            "Change your password",
            "Back"
        ];

        switch (InteractiveMenu(options))
        {
            case 0:
                string firstName = AskNewName("first name", user.FirstName);
                if (ConfirmChange("first name", user.FirstName, firstName)) UserLogic.UpdateFirstName(user, firstName);
                break;
            case 1:
                string lastName = AskNewName("last name", user.LastName);
                if (ConfirmChange("last name", user.LastName, lastName)) UserLogic.UpdateLastName(user, lastName);
                break;
            case 2:
                string email = AskNewEmail(user.EmailAddress);
                if (ConfirmChange("email", user.EmailAddress, email)) UserLogic.UpdateEmail(user, email);
                break;
            case 3:
                string dob = AskNewDob(user, currentDob);
                if (ConfirmChange("date of birth", currentDob, dob)) UserLogic.UpdateDob(user, dob);
                break;
            case 4:
                string phone = AskNewPhoneNumber(user.PhoneNumber);
                if (ConfirmChange("phone number", user.PhoneNumber, phone)) UserLogic.UpdatePhoneNumber(user, phone);
                break;
            case 5:
                CustomerFunctions.DeleteAccount();
                break;
            case 6:
                string password = AskNewPassword();
                if (password != "") UserLogic.UpdatePassword(user, password);
                break;
            case 7:
                return;
        }
    }
}



public static bool ConfirmChange(string label, string oldValue, string newValue)
{
    if (oldValue == newValue) return false;

    Console.WriteLine();
    Console.WriteLine($"Change {label} from '{oldValue}' to '{newValue}'?");
    return InteractiveMenu(["Confirm", "Cancel"]) == 0;
}



    public static string AskNewName(string label, string currentName)
    {
        while (true)
        {
            Console.Write($"New {label} (letters and spaces only, at least 2 characters): ");
            string input = Console.ReadLine()?.Trim() ?? "";
            if (input == "") return currentName;
            if (UserLogic.ValidateName(input)) return input;
            ShowInvalidChoiceWithMsg("A name can only contain letters and spaces, and must be at least 2 characters", 2000);
        }
    }

    public static string AskNewEmail(string currentEmail)
    {
        while (true)
        {
            Console.Write("New email (name@domain.com): ");
            string input = Console.ReadLine()?.Trim().ToLower() ?? "";
            if (input == "") return currentEmail;
            if (input == currentEmail.ToLower()) return currentEmail;
            if (UserLogic.ValidateEmail(input)) return input;
            ShowInvalidChoiceWithMsg("This email is invalid or already in use.", 2000);
        }
    }
    public static string AskNewDob(UserModel user, string currentDob)
    {
        while (true)
        {
            Console.Write("New date of birth (DD-MM-YYYY): ");
            string input = Console.ReadLine()?.Trim() ?? "";
            if (input == "") return currentDob;
            if (!UserLogic.ValidateDob(input))
            {
                ShowInvalidChoiceWithMsg("Invalid date. Use DD-MM-YYYY, and the date can't be in the future.", 2000);
                continue;
            }

            if (!UserLogic.CanChangeDob(user, input))
            {
                ShowInvalidChoiceWithMsg("You have an 18+ item in a reservation, so you can't change your date of birth to under 18.", 4000);
                return currentDob;
            }

            return input;
        }
    }
    public static string AskNewPhoneNumber(string currentPhone)
    {
        while (true)
        {
            Console.Write("New phone number (+31612345678 or 0612345678): ");
            string input = Console.ReadLine()?.Replace(" ", "") ?? "";
            if (input == "") return currentPhone;
            if (UserLogic.ValidatePhoneNumber(input)) return input;
            ShowInvalidChoiceWithMsg("Invalid phone number. Use a format like +31612345678, or 0612345678", 2000);
        }
    }

    public static string AskNewPassword()
    {
        string oldPassword = UserLogic.InterceptPassword("Please enter your old password: ").Trim();
        if (!UserLogic.CheckIfPasswordsMatch(oldPassword))
        {
            ShowInvalidChoiceWithMsg("Your old password was wrong.", 2000);
            return "";
        }

        const string newPasswordPrompt = "Please enter your new password (min. 6 characters, including a special character): ";
        string newPassword = UserLogic.InterceptPassword(newPasswordPrompt).Trim();
        while (!UserLogic.ValidatePassword(newPassword))
        {
            ShowInvalidChoiceWithMsg("Password does not meet the requirements!", 2000);
            newPassword = UserLogic.InterceptPassword(newPasswordPrompt).Trim();
        }

        return newPassword;
    } 

    public static bool AskDeleteAccount()
    {
        Console.WriteLine("Are you sure you want to delete your account?");
        if (InteractiveMenu(["Confirm", "Cancel"]) != 0) return false;

        string password = UserLogic.InterceptPassword("Please enter your password to delete your account: ");
        if (!UserLogic.CheckIfPasswordsMatch(password))
        {
            ShowInvalidChoiceWithMsg("Wrong password. Your account was not deleted.", 2000);
            return false;
        }
        UserLogic.DeleteCustomer(UserLogic.CurrentAccount!);
        UserLogic.Logout();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Your account has been deleted.");
        Console.ResetColor();
        Thread.Sleep(2000);
        return true;
    }

    private static void ShowInvalidChoiceWithMsg(string msg, int timeout)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(msg);
        Console.ResetColor();
        Thread.Sleep(timeout);
    }

    private static void ShowInvalidChoice()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Invalid input.");
        Console.ResetColor();
        Thread.Sleep(1000);
    }

    public static void About()
    {
        ShowRestaurantName();
        Console.WriteLine("About\n");
        Console.WriteLine(@"
White Smoke is built around one idea: cook with fire, and let the ingredients do the talking.
Our Pitmasters tend an open fire daily, slowly cooking meat, fish, and vegetables until they develop deep, smoky flavour without losing their freshness.
Every dish is finished light and bright, so the smoke adds depth instead of weight.
We keep the menu honest and the method simple, because good fire-cooked food doesn’t need much else.

Pull up a chair. The fire is already lit.

The crew:
 - Marcus Hale, Head Pitmaster: runs the fire and the cooking schedule.
 - Elena Voss, Pitmaster, Fish and Vegetables: handles the delicate cooks over open flame.
 - Tomás Rivera, Sous Chef: finishes the dishes and keeps the plates light and fresh.
 - Priya Nair, Front of House Manager: seats guests and runs the floor.

            ");

        Console.WriteLine(@"
Welcome to White Smoke, where fire and smoke bring every dish to life.
Our pitmasters slowly cook meat, fish and vegetables over an open fire,
for deep flavour with a light, fresh finish.
Take a seat, the fire is already lit.

Address
  White Smoke
  Wijnhaven 107
  3011 WN Rotterdam
  The Netherlands

Opening hours
  Monday        Closed
  Tuesday       Closed
  Wednesday     17:00 - 23:00
  Thursday      17:00 - 23:00
  Friday        17:00 - 23:00
  Saturday      12:00 - 23:00
  Sunday        12:00 - 22:00
");

        Console.WriteLine("Press enter to go back");
        Console.ReadLine();
        Console.Clear();
    }

    public static int InteractiveMenu(string[] menuOptions)
    {
        ConsoleKeyInfo key;
        int option = 0;
        int maxMenuOptionNumber = menuOptions.Length - 1;
        bool notSelected = true;
        (int left, int top) = Console.GetCursorPosition();

        while (notSelected)
        {
            Console.SetCursorPosition(left, top);
            
            Console.WriteLine("Press up/down arrows to go over the options");
            Console.WriteLine("Press enter to confirm option");
            for (int i = 0; i < menuOptions.Length; i++)
            {
                Console.WriteLine($"{(option == i ? $"→ {menuOptions[i]}" : $"  {menuOptions[i]}")}");
            }

            key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.DownArrow:
                    option = (option == maxMenuOptionNumber) ? maxMenuOptionNumber : option + 1;
                    break;
                case ConsoleKey.UpArrow:
                    option = (option == 0) ? 0 : option - 1;
                    break;
                case ConsoleKey.Enter:
                    notSelected = false;
                    break;
            }
        }

        return option;
    }
}
