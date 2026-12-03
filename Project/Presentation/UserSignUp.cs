namespace Project.Presentation;
public class UserSignUp
{
    private static readonly UserLogic _userLogic = new();

    public static void Start()
    {
        Console.WriteLine("Account Sign up\n");

        string firstName = AskValid("Please enter your first name: ", UserLogic.ValidateName, "Please enter a name with at least 2 characters.");
        string lastName = AskValid("Please enter your last name: ", UserLogic.ValidateName, "Please enter a name with at least 2 characters.");
        DateTime dateOfBirth = AskDateOfBirth();
        string email = AskEmail();
        string phoneNumber = AskValid("Please enter your phone number: ", UserLogic.ValidatePhoneNumber, "Invalid phone number! Please enter 8 to 15 digits.");
        string password = UserLogin.InterceptPassword();

        _userLogic.CreateAccount(firstName, lastName, email, phoneNumber, password, dateOfBirth);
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
            Console.Write("Date of birth (dd-MM-yyyy): ");
            string? input = Console.ReadLine()?.Trim();
            if (DateTime.TryParseExact(input, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date)
                && date.Date <= DateTime.Today
                && date.Date >= DateTime.Today.AddYears(-120))
            {
                return date.Date;
            }
            ShowError("Please enter a valid date in dd-MM-yyyy format.");
        }
    }

    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
    }
}
