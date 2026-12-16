using System.Globalization;
using Project.Presentation;

public class UserLogic
{
    public static string[] formats = { "d-M-yyyy" };
    public static UserModel? CurrentAccount { get; private set; }
    private UserAccess _access = new();

    public UserLogic()
    {
    }
    public static bool HasReservations(UserModel customer)
    {
        return ReservationLogic.GetWithUserID(customer.Id).Count > 0;
    }
    public static void DeleteCustomer(UserModel customer)
    {
        foreach (ReservationModel reservation in ReservationLogic.GetWithUserID(customer.Id))
        {
            ReservationLogic.Delete(reservation.Id);
        }
        UserAccess.DeleteCustomer(customer);
    }

    public static bool CheckIfPasswordsMatch(string oldPassword)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(oldPassword, CurrentAccount!.Password);
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }

    public UserModel? CheckLogin(string email, string password)
    {
        email = email.Trim().ToLowerInvariant();
        UserModel? acc = UserAccess.GetByEmail(email);
        if (acc != null && BCrypt.Net.BCrypt.Verify(password, acc.Password))
        {
            CurrentAccount = acc;
            return acc;
        }
        return null;
    }

    public static bool CheckPassword(UserModel account, string password)
    {
        return BCrypt.Net.BCrypt.Verify(password, account.Password);
    }

    public void CreateAccount(string firstname, string lastname, string email, string phone, string password, DateTime dateOfBirth, string role = "Customer")
    {
        string hashedPassword = HashPassword(password);

        UserModel acc = new UserModel(0, email, hashedPassword, firstname, lastname, phone, role, dateOfBirth);
        acc.Id = _access.Write(acc);
        CurrentAccount = acc;
    }

    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool ValidateEmail(string email)
    {
        return IsValidEmailFormat(email) && !EmailExists(email);
    }

    public static bool ValidateDob(string dateOfBirth)
    {
        if (DateTime.TryParseExact(dateOfBirth, "d-M-yyyy", null, DateTimeStyles.None, out DateTime date)
            && date.Date <= DateTime.Today
            && date.Date >= DateTime.Today.AddYears(-120))
        {
            return true;
        }

        return false;
    }

    public static bool EmailExists(string email)
    {
        return UserAccess.GetByEmail(email) != null;
    }

    private static readonly List<char> SpecialChars = new()
    {
        '#', '$', '%', '^', '&', '(', ')', '*', '"', '\'', ',', '/',
        '!', '?', '~', '`', '=', '[', ']', '{', '}',
        '|', '\\', ':', ';', '<', '>', ' ', '_'
    };

    public static bool IsValidEmailFormat(string email)
    {
        if (email == null || string.IsNullOrEmpty(email))
        {
            return false;
        }
        bool doesNotStartsWithDot = email[0] != '.';
        // onderdelen van het e-mailadres
        string[] parts = email.Split('@');
        // tekst voor de @
        string name = parts[0];
        // tekst na de @ (leeg als er geen @ is)
        string domain = parts.Length > 1 ? parts[^1] : string.Empty;
        int lastDot = domain.LastIndexOf('.');
        // tekst tussen de @ en de .
        string domainName = lastDot == -1 ? string.Empty : domain[..lastDot];
        // tekst na de .
        string extension = lastDot == -1 ? string.Empty : domain[(lastDot + 1)..];
        // niet leeg
        bool notEmpty = !string.IsNullOrWhiteSpace(email);
        // geen ongeldige tekens
        bool noInvalidChars = !email.Any(c => SpecialChars.Contains(c));
        // precies een @
        bool hasOneAt = parts.Length == 2;
        // naam minimaal 3 tekens
        bool nameLongEnough = name.Length >= 3;
        // de . komt na de @, met tekst ertussen
        bool hasDotAfterAt = lastDot != -1;
        // domeinnaam minimaal 2 tekens
        bool domainNameLongEnough = domainName.Length >= 2;
        // extensie minimaal 2 tekens
        bool extensionLongEnough = extension.Length >= 2;
        // geen twee punten naast elkaar
        bool noDoubleDots = !email.Contains("..");
        // Check of er geen punt staat achter de @
        int AtLocation = email.IndexOf("@");
        bool checkNoDotAfterAt;
        try
        {
            checkNoDotAfterAt = email[AtLocation + 1] != '.';
        }
        catch
        {
            checkNoDotAfterAt = false;
        }
        // Check of er geen punt staat voor de @
        bool checkNoDotBeforeAt;
        try
        {
            checkNoDotBeforeAt = email[AtLocation - 1] != '.';
        }
        catch
        {
            checkNoDotBeforeAt = false;
        }

        return notEmpty
               && doesNotStartsWithDot
               && checkNoDotAfterAt
               && checkNoDotBeforeAt
               && noInvalidChars
               && hasOneAt
               && nameLongEnough
               && hasDotAfterAt
               && domainNameLongEnough
               && extensionLongEnough
               && noDoubleDots;
    }
    public static bool ValidatePhoneNumber(string? phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return false;
        }

        bool isInternational = phoneNumber.StartsWith("+");

        string digits = phoneNumber;
        if (isInternational)
        {
            digits = phoneNumber.Substring(1);
        }

        if (!digits.All(char.IsDigit))
        {
            return false;
        }

        if (isInternational)
        {
            return digits.Length == 11;
        }

        return digits.Length == 10 && digits.StartsWith("0");
    }
    
    public static string InterceptPassword(string msg)
    {
        Console.Write(msg);
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }
            if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write('*');
            }
        }
        return password;
    }

    public static bool ValidateName(string? name)
    {
        // niet leeg
        if (string.IsNullOrWhiteSpace(name)) return false;
        name = name.Trim();

        var list = new List<char> {'0','1','2','3','4','5','6','7','8','9'};
        var list2 = new List<char>
        {
            '#', '@', '$', '%', '^', '&', '(', ')', '*', '"', '\'', ',', '.', '/',
            '!', '?', '~', '`', '-', '_', '=', '+', '[', ']', '{', '}',
            '|', '\\', ':', ';', '<', '>'
        };

        // losse woorden van de naam
        string[] words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries); // Potential AI usage
        // geen cijfers of speciale tekens
        bool noInvalidChars = !name.Any(c => list.Contains(c) || list2.Contains(c));
        // minimaal 2 tekens
        bool longEnough = name.Length > 1;
        // maximaal 30 tekens
        bool notTooLong = name.Length <= 30;
        // maximaal 3 woorden (bijv. "van der Berg")
        bool notTooManyWords = words.Length <= 3;
        // geen dubbele spaties
        bool noDoubleSpaces = !name.Contains(" ");

        return noInvalidChars
               && longEnough
               && notTooLong
               && notTooManyWords
               && noDoubleSpaces;
    }

    public static bool IsLoggedIn()
    {
        return CurrentAccount != null;
    }
    
    public static void Logout()
    {
        CurrentAccount = null;
    }
    
    public static bool IsAdmin()
    {
        return CurrentAccount?.Role is "Admin";
    }

    public static bool IsAdult(DateTime? dateOfBirth)
    {
        if (dateOfBirth == null) return false;

        DateTime today = DateTime.Today;
        int age = today.Year - dateOfBirth.Value.Year;
        if (dateOfBirth.Value.Date > today.AddYears(-age)) age--;
        return age >= 18;
    }

    public static List<UserModel> GetAllCustomers_ExceptPassword()
    {
        return UserAccess.GetAllCustomers_ExceptPassword();
    }
    
    public static List<UserModel> GetAllAdmins_ExceptPassword()
    {
        return UserAccess.GetAllAdmins_ExceptPassword();
    }

    public static void UpdateFirstName(UserModel customer, string newFirstName)
    {
        UserAccess.UpdateFirstName(customer, newFirstName);
        customer.FirstName = newFirstName;
    }

    public static void UpdateLastName(UserModel customer, string newLastName)
    {
        UserAccess.UpdateLastName(customer, newLastName);
        customer.LastName = newLastName;
    }

    public static void UpdateEmail(UserModel customer, string newEmail)
    {
        UserAccess.UpdateEmail(customer, newEmail.ToLower());
        customer.EmailAddress = newEmail.ToLower();
    }

    public static void UpdateDob(UserModel customer, string newDob)
    {
        DateTime dob = DateTime.ParseExact(newDob, formats, CultureInfo.InvariantCulture, DateTimeStyles.None);
        string formattedDob = dob.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

        UserAccess.UpdateDob(customer, formattedDob);
        customer.DateOfBirth = dob;
    }

    private static bool HasAdultItemInReservations(UserModel customer)
    {
        foreach (ReservationModel reservation in ReservationLogic.GetWithUserID(customer.Id))
        {
                foreach (OrderLineModel line in OrderLogic.GetOrder(reservation.Id))
            {
                if (MenuLogic.IsAdultItem(line.MenuItem)) return true;
            }
        }
        return false;
    }

    public static bool CanChangeDob(UserModel customer, string newDob)
    {
        DateTime dob = DateTime.ParseExact(newDob, formats, CultureInfo.InvariantCulture);
        if (IsAdult(dob)) return true;
        return !HasAdultItemInReservations(customer);
    }

    public static void UpdatePhoneNumber(UserModel customer, string newPhoneNumber)
    {
        UserAccess.UpdatePhoneNumber(customer, newPhoneNumber);
        customer.PhoneNumber = newPhoneNumber;
    }

    public static void UpdatePassword(UserModel customer, string newPassword)
    {
        string hashedPassword = HashPassword(newPassword);
        UserAccess.UpdatePassword(customer, hashedPassword);
        customer.Password = hashedPassword;
    }

    public static UserModel GetCustomerById(long id)
    {
        return UserAccess.GetById(id);
    }

    public static List<UserModel> SearchCustomers(string searchTerm)
    {
        List<UserModel> allCustomers = GetCustomers();
        return allCustomers.Where(a => a.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) 
        || a.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || 
        a.EmailAddress.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public static List<UserModel> GetCustomers()
    {
        List<UserModel> customers = new List<UserModel>();
        foreach (UserModel user in UserLogic.GetAllCustomers_ExceptPassword())
        {
            if (user != null && user.Id != UserLogic.CurrentAccount.Id)
            {
                customers.Add(user);
            }
        }
        return customers;
    }

    public static bool ValidatePassword(string password)
    {
        bool lengthCheck = false;
        bool symbolCheck = false;
        var symbols = new List<char>
        {
            '#', '@', '$', '%', '^', '&', '(', ')', '*', '"', '\'', ',', '.', '/',
            '!', '?', '~', '`', '-', '_', '=', '+', '[', ']', '{', '}',
            '|', '\\', ':', ';', '<', '>'
        };
        if (password.Length > 5)
        {
            lengthCheck = true;
        }
        foreach (var character in password)
        {
            if (symbols.Contains(character))
            {
                symbolCheck = true;
                break;
            }
        }

        if (lengthCheck && symbolCheck)
        {
            return true;
        }
        return false;
    }
}
