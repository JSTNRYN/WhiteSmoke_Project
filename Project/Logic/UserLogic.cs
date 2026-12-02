using System.Text;
using Project.Presentation;

public class UserLogic
{
    public static UserModel? CurrentAccount { get; private set; }
    private UserAccess _access = new();

    public UserLogic()
    {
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

    private string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public static bool ValidateEmail(string email)
    {
        return IsValidEmailFormat(email) && !EmailExists(email);
    }

    public static bool EmailExists(string email)
    {
        return UserAccess.GetByEmail(email) != null;
    }

    public static bool IsValidEmailFormat(string? email)
    {
        return !string.IsNullOrWhiteSpace(email) && email.Contains("@") && email.Contains(".");
    }

    public static bool ValidatePhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return false;
        }

        string digits = phoneNumber.StartsWith("+") ? phoneNumber.Substring(1) : phoneNumber;

        if (digits.Length == 0 || !digits.All(char.IsDigit))
        {
            return false;
        }

        return digits.Length >= 8 && digits.Length <= 15;
    }

    public static bool ValidateName(string? name)
    {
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

    public static void UpdateFirstName(UserModel customer, string newFirstName)
    {
        UserAccess.UpdateFirstName(customer, newFirstName);
    }

    public static void UpdateLastName(UserModel customer, string newLastName)
    {
        UserAccess.UpdateLastName(customer, newLastName);
    }

    public static void UpdateEmail(UserModel customer, string newEmail)
    {
        UserAccess.UpdateEmail(customer, newEmail);
    }

    public static void UpdatePhoneNumber(UserModel customer, string newPhoneNumber)
    {
        UserAccess.UpdatePhoneNumber(customer, newPhoneNumber);
    }

    public static UserModel GetCustomerById(int id)
    {
        return UserAccess.GetById(id);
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
    // een linq die jou input vergelijkt met wat er staat in de usertabel nv email.contains input en firstame, lastname
    // etc k noem hem searchCustomer die moet dan zijn data in een array ofs geven aan interactive menu
    
}