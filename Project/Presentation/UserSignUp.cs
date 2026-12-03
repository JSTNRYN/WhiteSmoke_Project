namespace Project.Presentation;
public class UserSignUp
{
    private static readonly UserLogic _userLogic = new();

    public static void Start()
    {
        Console.WriteLine("Account Sign up\n");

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
            string password = UserLogic.InterceptPassword("Please enter your password: ").Trim();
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
        Console.Write("Please enter your e-mail: ");
        return Console.ReadLine();
    }

    private static string AskValid(string prompt, Func<string, bool> validate, string error)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim();
            if (validate(input)) return input;
            ShowError(error);
        }
    }

    private static string AskEmail()
    {
        while (true)
        {
            Console.Write("Please enter your e-mail: ");
            string email = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            if (UserLogic.ValidateEmail(email)) return email;
            ShowError(UserLogic.EmailExists(email) ? "This email is already registered!" : "Invalid email format!");
        }
    }

    private static DateTime AskDateOfBirth()
    {
        while (true)
        {
            Console.Write("Please enter your phone number: ");
            string? input = Console.ReadLine().Trim();
            if (IsQuit(input)) return null;
            // Spaties en streepjes weghalen
            string phoneNumber = input.Replace(" ", "");
            if (!UserLogic.ValidatePhoneNumber(phoneNumber))
            {
                ShowError("Invalid phone number");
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
