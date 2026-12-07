namespace Project.Presentation;
public class UserSignUp
{
    private static UserLogic _userLogic = new UserLogic();
    public static string[] formats = { "dd-MM-yyyy", "d-MM-yyyy", "d-M-yyyy", "dd-m-yyyy" };

    public static void Start()
    {
        Console.Clear();
        Console.WriteLine("Account Sign up\n");
        Console.WriteLine("Press q and enter to go back");

        string firstName = AskFirstName() ?? string.Empty;
        if (IsQuit(firstName)) return;
        while (!UserLogic.ValidateName(firstName))
        {
            ShowError("Please enter a name with at least 2 characters.");
            firstName = AskFirstName() ?? string.Empty;
            if (IsQuit(firstName)) return;
        }

        string lastName = AskLastName() ?? string.Empty;
        if (IsQuit(lastName)) return;
        while (!UserLogic.ValidateName(lastName))
        {
            ShowError("Please enter a name with at least 2 characters.");
            lastName = AskLastName() ?? string.Empty;
            if (IsQuit(lastName)) return;
        }

        DateTime? dateOfBirth = AskDateOfBirth();
        if (dateOfBirth == null) return;

        string email = (AskEmail() ?? string.Empty).ToLowerInvariant();
        if (IsQuit(email)) return;
        while (!UserLogic.ValidateEmail(email))
        {
            if (UserLogic.EmailExists(email))
            {
                ShowError("This email is already registered!");
            }
            else
            {
                ShowError("Invalid email format!");
            }
            email = (AskEmail() ?? string.Empty).ToLowerInvariant();
            if (IsQuit(email)) return;
        }

        string? phoneNumber = AskPhoneNumber();
        if (phoneNumber == null) return;
        while (true)
        {
            string password = UserLogic.InterceptPassword("Please enter your password (min. 6 characters, including a special character): ").Trim();
            if (IsQuit(password)) return;
            if (!UserLogic.ValidatePassword(password))
            {
                UserLogin.ShowError("Your password must be at least 6 characters and contain a special character.");
                continue;
            }
            _userLogic.CreateAccount(firstName, lastName, email, phoneNumber, password, dateOfBirth.Value);
            break;
        }
    }

    private static bool IsQuit(string? input)
    {
        return input.Trim().ToLower() == "q";
    }

    public static string? AskEmail()
    {
        Console.Write("Please enter your e-mail (name@domain.com): ");
        return Console.ReadLine();
    }

    public static string? AskFirstName()
    {
        Console.Write("Please enter your first name (letters and spaces only, at least 2 characters): ");
        return Console.ReadLine();
    }

    public static string? AskLastName()
    {
        Console.Write("Please enter your last name (letters and spaces only, at least 2 characters): ");
        return Console.ReadLine();
    }

    public static DateTime? AskDateOfBirth()
    {
        const string format = "d-MM-yyyy";

        while (true)
        {
            Console.Write("Date of birth (DD-MM-YYYY): ");
            string? input = Console.ReadLine();
            if (IsQuit(input)) return null;

            if (DateTime.TryParseExact(input, format, null, System.Globalization.DateTimeStyles.None, out DateTime date)
                && date.Date <= DateTime.Today
                && date.Date >= DateTime.Today.AddYears(-120))
            {
                return date.Date;
            }

            ShowError("Invalid date. Use DD-MM-YYYY, and the date can't be in the future.");
        }
    }

   

    public static string? AskPhoneNumber()
    {
        while (true)
        {
            Console.Write("Please enter your phone number (+31612345678 or 0612345678): ");
            string? input = Console.ReadLine().Trim();
            if (IsQuit(input)) return null;
            // Alle spaties weghalen
            string phoneNumber = input.Replace(" ", "");
            if (!UserLogic.ValidatePhoneNumber(phoneNumber))
            {
                ShowError("Invalid phone number. Use a format like +31612345678, or 0612345678");
                continue;
            }

            return phoneNumber;
        }
    }

    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
    }
}