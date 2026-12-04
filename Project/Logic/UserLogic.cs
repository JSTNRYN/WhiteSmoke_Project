using System.Globalization;
using Project.Presentation;

public class UserLogic
{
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
        try
        {
            DateTime dob = DateTime.ParseExact(dateOfBirth, "dd-MM-yyyy", CultureInfo.InvariantCulture);

            if (dob > DateTime.Today)
            {
                return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool EmailExists(string email)
    {
        return UserAccess.GetByEmail(email) != null;
    }

    private static bool IsValidEmailFormat(string? email)
    {
        // Leeg of null mag niet (moet eerst, anders crasht de rest)
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        var specialchars = new List<char>
        {
            '#', '$', '%', '^', '&', '(', ')', '*', '"', '\'', ',', '/',
            '!', '?', '~', '`', '=', '[', ']', '{', '}',
            '|', '\\', ':', ';', '<', '>', ' '
        };

        int atPosition = email.IndexOf('@');
        int dotPosition = email.LastIndexOf('.');

        // geen speciale tekens
        bool noSpecialChars = true;
        foreach (char character in email)
        {
            if (specialchars.Contains(character))
            {
                noSpecialChars = false;
            }
        }

        // tekst voor de @
        bool hasTextBeforeAt = atPosition >= 1;

        // je mag maar een @ hebben
        bool hasOneAt = atPosition == email.LastIndexOf('@');

        // de . Komt na de @, met tekst ertussen
        bool dotAfterAt = dotPosition >= atPosition + 2;

        // minimaal 5 tekens voor de @
        bool enoughBeforeAt = atPosition >= 5;

        // minimaal 5 tekens tussen de @ en de .
        bool enoughBetweenAtAndDot = dotPosition - atPosition - 1 >= 5;

        // tekst na de .
        bool hasTextAfterDot = dotPosition < email.Length - 1;

        return noSpecialChars
               && hasTextBeforeAt
               && hasOneAt
               && dotAfterAt
               && enoughBeforeAt
               && enoughBetweenAtAndDot
               && hasTextAfterDot;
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
        var list = new List<char> {'0','1','2','3','4','5','6','7','8','9'};
        var list2 = new List<char>
        {
            '#', '@', '$', '%', '^', '&', '(', ')', '*', '"', '\'', ',', '.', '/',
            '!', '?', '~', '`', '-', '_', '=', '+', '[', ']', '{', '}',
            '|', '\\', ':', ';', '<', '>'
        };       
        foreach (var character in name)
        {
           if(list.Contains(character) || list2.Contains(character))
           {
               return false;
           }
        }
        return !string.IsNullOrWhiteSpace(name) && name.Trim().Length > 1;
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
        UserAccess.UpdateDob(customer, newDob);
        customer.DateOfBirth = DateTime.ParseExact(newDob, "dd-MM-yyyy", CultureInfo.InvariantCulture);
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
        DateTime dob = DateTime.ParseExact(newDob, "dd-MM-yyyy", CultureInfo.InvariantCulture);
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
