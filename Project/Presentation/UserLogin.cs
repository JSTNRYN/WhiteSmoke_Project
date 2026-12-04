using Project.Presentation;

static class UserLogin
{
    private static readonly UserLogic UserLogic = new();

    public static void Start()
    {
        Console.Clear();
        Console.WriteLine("Account Login\n");
        Console.WriteLine("Press q and enter to go back");

        while (true)
        {
            string email = (UserSignUp.AskEmail() ?? string.Empty).Trim().ToLowerInvariant();
            if (IsQuit(email)) return;
            while (!IsValidEmailFormat(email))
            {
                ShowError("Invalid email format!");
                email = (UserSignUp.AskEmail() ?? string.Empty).Trim().ToLowerInvariant();
                if (IsQuit(email)) return;
            }

            string password = UserLogic.InterceptPassword("Please enter your password: ").Trim();
            if (IsQuit(password)) return;

            UserModel? account = UserLogic.CheckLogin(email, password);
            if (account != null) return; // logged in

            ShowError("No account found with that email and password combination.");
        }
    }

    private static bool IsValidEmailFormat(string email) =>
        UserLogic.EmailExists(email) || UserLogic.ValidateEmail(email);

    private static bool IsQuit(string? input) =>
        input?.Trim().ToLower() == "q";

    public static string InterceptPassword()
    {
        Console.Write("Please enter your password: ");
        string password = string.Empty;
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }
            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write('*');
            }
        }
    }

    public static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
        Thread.Sleep(2000);
    }
}