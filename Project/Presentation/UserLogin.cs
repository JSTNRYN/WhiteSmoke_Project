static class UserLogin
{
    private static readonly UserLogic UserLogic = new();

    public static void Start()
    {
        Console.Write("Please enter your e-mail: ");
        string? email = Console.ReadLine()?.Trim().ToLower();
        string? password = UserLogic.InterceptPassword("Please enter your password: ");

        UserModel? account = email != null && password != null
            ? UserLogic.CheckLogin(email, password)
            : null;

        if (account == null) ShowError("No account found with that email and password combination.");
    }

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

    private static void ShowError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{message}");
        Console.ResetColor();
        Thread.Sleep(2000);
    }
}
