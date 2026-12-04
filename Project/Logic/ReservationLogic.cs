using System.Globalization;

public class ReservationLogic
{
    public ReservationModel? currentReservation { get; private set; }

    public static List<ReservationModel> GetWithUserID(long User)
    {
        return ReservationAccess.GetWithUserID(User);
    }

    public static long Write(ReservationModel reservation)
    {
        return ReservationAccess.Write(
            UserLogic.CurrentAccount!,
            reservation.PartySize,
            reservation.Date,
            reservation.TimeSlot,
            reservation.TableId);
    }

    public static List<TableModel> GetTablesForReservation(int partySize)
    {
        ReservationModel reservation = new ReservationModel
        {
            PartySize = partySize
        };
        return GetTablesForReservation(reservation);
    }

    public static List<TableModel> GetTablesForReservation(ReservationModel reservation)
    {
        return TableAccess.GetWithMinimumCapacity((int)reservation.PartySize);
    }

    public static List<TableModel> GetAvailableTables(ReservationModel reservation)
    {
        List<long> reservedTableIds = GetReservedTableIds(reservation);
        List<TableModel> availableTables = new List<TableModel>();

        foreach (TableModel table in TableAccess.GetWithMinimumCapacity((int)reservation.PartySize))
        {
            if (!reservedTableIds.Contains(table.Id))
            {
                availableTables.Add(table);
            }
        }

        return availableTables;
    }

    public static List<TableModel> GetAvailableTables(string date, int partySize, string timeSlot)
    {
        return GetAvailableTables(new ReservationModel
        {
            Date = date,
            PartySize = partySize,
            TimeSlot = timeSlot
        });
    }

    public static List<long> GetReservedTableIds(ReservationModel reservation)
    {
        List<long> reservedTableIds = new List<long>();

        foreach (var existing in ReservationAccess.GetAllByDate(reservation.Date))
        {
            if (existing.TimeSlot == reservation.TimeSlot)
            {
                reservedTableIds.Add(existing.TableId);
            }
        }

        return reservedTableIds;
    }

    public static bool IsValidateDate(string date)
    {
        if (date == null || date == "")
        {
            return false;
        }

        if (!DateTime.TryParse(date, new CultureInfo("nl-NL"), DateTimeStyles.None, out DateTime parsedDate))
        {
            return false;
        }

        DateTime currentDate = DateTime.Today;
        DateTime OneYearAhead = currentDate.AddDays(365);

        return parsedDate.Date >= currentDate && parsedDate.Date <= OneYearAhead;
    }

    public static bool IsValidDateFormat(string date)
    {
        if (date == null || date == "")
        {
            return false;
        }

        return DateTime.TryParseExact(date, "dd-MM-yyyy", new CultureInfo("nl-NL"), DateTimeStyles.None, out _);
    }

        public static List<ReservationModel> GetAll()
    {
        return ReservationAccess.GetAll();
    }

    public static ReservationModel? GetById(long id)
    {
        return ReservationAccess.GetById(id);
    }

    public static bool Update(ReservationModel reservation)
    {
        ReservationModel? existing = ReservationAccess.GetById(reservation.Id);
        if (existing == null)
        {
            return false;
        }

        if (!IsValidDateFormat(reservation.Date) || !IsValidateDate(reservation.Date))
        {
            return false;
        }

        if (!SeatCount.WithinRange((int)reservation.PartySize))
        {
            return false;
        }

        ReservationAccess.Update(reservation);
        return true;
    }

    public static bool Delete(long id)
    {
        ReservationModel? existing = ReservationAccess.GetById(id);
        if (existing == null)
        {
            return false;
        }

        ReservationAccess.Delete(id);
        return true;
    }

    public static string CleanIBAN(string input) => input.Replace(" ", "").ToUpper(); // A IBAN has no spaces and is uppercase

    public static bool IBANLandCodeCheck(string input)
    {
        string text = CleanIBAN(input);
        if (text is null || text == "")
        {
            return false;
        }

        string landCode = text.Substring(0, 2);
        return landCode == "NL";
    }

    public static bool IBANLength(string input) => CleanIBAN(input).Length == 18;

    // Valideert of the IBAN wel of niet een ING, ABN AMBRO of Rabobank account is
    public static bool IBANBankCode(string input)
    {
        string text = CleanIBAN(input);
        string[] dutchBackCodes = ["INGB", "ABNA", "RABO"];

        foreach(string bankCode in dutchBackCodes)
        {
            if(text.Contains(bankCode))
            {
                return true;
            }
        }

        return false;
    }

    /* 
    Volgens Google:
        De Modulo-97-check (controlesom).
        Dit is de belangrijkste wiskundige controle om typfouten te vangen.
        Het systeem haalt eerst alle spaties weg en verplaatst de eerste vier tekens (landcode + de twee controlecijfers) naar het einde van het nummer.
        Vervolgens worden alle letters omgezet naar cijfers (A = 10, B = 11, ..., Z = 35). Het enorme getal dat hieruit ontstaat wordt gedeeld door 97.
        Alleen als de restwaarde exact 1 is, klopt het controlegetal en is de IBAN-structuur geldig.
    */
    public static bool IBANValidate(string input)
    {
        if (!IBANLength(input) || !IBANLandCodeCheck(input))
        {
            return false;
        }

        string cleanedInput = CleanIBAN(input);
        string rearranged = cleanedInput[4..] + cleanedInput[..4];

        int remainder = 0;
        foreach (char character in rearranged)
        {
            if (char.IsAsciiDigit(character))
            {
                remainder = (remainder * 10 + (character - '0')) % 97;
            }
            else if (char.IsAsciiLetterUpper(character))
            {
                remainder = (remainder * 100 + character - 'A' + 10) % 97;
            }
            else
            {
                return false;
            }
        }

        return remainder == 1;
    }
}
