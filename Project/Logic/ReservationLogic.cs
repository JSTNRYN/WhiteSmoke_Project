using System.Globalization;

public class ReservationLogic
{
    public ReservationModel? currentReservation { get; private set; }

    public static List<ReservationModel> GetWithUserID(long User)
    {
        return ReservationAccess.GetWithUserID(User);
    }

    // Key is de dag, Value is een tuple met openingstijd en sluitingstijd
    // Het vraagteken betekent dat de tuple null mag zijn
    // Potential AI
    public static readonly Dictionary<DayOfWeek, (TimeSpan Open, TimeSpan Close)?> OpeningHours = new()
    {
        { DayOfWeek.Monday, null },
        { DayOfWeek.Tuesday, null },
        { DayOfWeek.Wednesday, (new TimeSpan(17, 0, 0), new TimeSpan(23, 0, 0)) },
        { DayOfWeek.Thursday, (new TimeSpan(17, 0, 0), new TimeSpan(23, 0, 0)) },
        { DayOfWeek.Friday, (new TimeSpan(17, 0, 0), new TimeSpan(23, 0, 0)) },
        { DayOfWeek.Saturday, (new TimeSpan(12, 0, 0), new TimeSpan(23, 0, 0)) },
        { DayOfWeek.Sunday, (new TimeSpan(12, 0, 0), new TimeSpan(22, 0, 0)) },
    };


    // Geeft een lijst terug met de begintijden van alle tijdsloten van 2 uur op een datum
    public static List<TimeSpan> GetTimeSlots(DateTime date)
    {
        // lege lijst begintijden
        var slots = new List<TimeSpan>();
        if (OpeningHours[date.DayOfWeek] is not var (open, close)) return slots;
        TimeSpan slotLength = TimeSpan.FromHours(2);

        // Ga door zolang het hele tijdslot eindigt op of voor de sluitingstijd
        // Na elke ronde schuift de begintijd 2 uur op
        for (TimeSpan start = open; start + slotLength <= close; start += slotLength) //slotLength is hier dan 2
        {
            slots.Add(start);
        }

        return slots;
    }

    public static long Write(ReservationModel reservation)
    {
        return ReservationAccess.Write(
            UserLogic.CurrentAccount!,
            reservation.PartySize,
            reservation.Date,
            reservation.TimeSlot,
            reservation.TableId,
            reservation.HotSeatIDs);
    }

    // Created by Justin, potential AI
    // public static List<TableModel> GetTablesForReservation(int partySize)
    // {
    //     ReservationModel reservation = new ReservationModel
    //     {
    //         PartySize = partySize
    //     };
    //     return GetTablesForReservation(reservation);
    // }

    // Created by Justin, potential AI
    // public static List<TableModel> GetTablesForReservation(ReservationModel reservation)
    // {
    //     return TableAccess.GetWithMinimumCapacity((int)reservation.PartySize);
    // }

    // Created by Justin, potential AI
    // public static List<TableModel> GetAvailableTables(ReservationModel reservation)
    // {
    //     List<long> reservedTableIds = GetReservedTableIds(reservation);
    //     List<TableModel> availableTables = new List<TableModel>();

    //     foreach (TableModel table in TableAccess.GetWithMinimumCapacity((int)reservation.PartySize))
    //     {
    //         if (!reservedTableIds.Contains(table.Id))
    //         {
    //             availableTables.Add(table);
    //         }
    //     }

    //     return availableTables;
    // }

    // Created by Justin, potential AI
    // public static List<TableModel> GetAvailableTables(string date, int partySize, string timeSlot)
    // {
    //     return GetAvailableTables(new ReservationModel
    //     {
    //         Date = date,
    //         PartySize = partySize,
    //         TimeSlot = timeSlot
    //     });
    // }

    // Created by Justin, potential AI
    // public static List<long> GetReservedTableIds(ReservationModel reservation, long? ignoreReservationId = null)
    // {
    //     List<long> reservedTableIds = new List<long>();

    //     foreach (var existing in ReservationAccess.GetAllByDate(reservation.Date))
    //     {
    //         if (existing.TimeSlot == reservation.TimeSlot && existing.Id != ignoreReservationId)
    //         {
    //             if (existing.TableId.HasValue)
    //                 reservedTableIds.Add(existing.TableId.Value);
    //         }
    //     }

    //     return reservedTableIds;
    // }

    // Created by Justin, potential AI
    // public static List<int> GetReservedHotSeatIds(string date, string timeSlot, long? ignoreReservationId = null)
    // {
    //     return ReservationAccess.GetAllByDate(date)
    //         .Where(reservation => reservation.TimeSlot == timeSlot && reservation.Id != ignoreReservationId)
    //         .SelectMany(reservation => ParseHotSeatIds(reservation.HotSeatIDs))
    //         .Distinct()
    //         .ToList();
    // }

    // Created by Justin, potential AI
    // public static List<int> ParseHotSeatIds(string? hotSeatIds)
    // {
    //     var ids = new List<int>();
    //     if (hotSeatIds == null)
    //         return ids;

    //     foreach (var part in hotSeatIds.Split(','))
    //     {
    //         if (int.TryParse(part.Trim().TrimStart('H', 'h'), out var id) && !ids.Contains(id))
    //             ids.Add(id);
    //     }

    //     return ids;
    // }

    // Created by Justin, potential AI
    // public static double GetDeposit(ReservationModel reservation)
    // {
    //     return reservation.TableId.HasValue
    //         ? 30
    //         : ParseHotSeatIds(reservation.HotSeatIDs).Count * 50;
    // }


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

        if (reservation.Date != existing.Date
            && (!IsValidDateFormat(reservation.Date) || !IsValidateDate(reservation.Date)))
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

    public static string CleanIBAN(string input) => input.Replace(" ", "").ToUpper();

    public static bool IBANLandCodeCheck(string input)
    {
        string text = CleanIBAN(input);
        if (text is null || text == "")
        {
            return false;
        }

        if (text.Length < 2)
        {
            return false;
        }

        string landCode = text.Substring(0, 2);
        return landCode.Equals("NL");
    }

    public static bool IBANLength(string input) => CleanIBAN(input).Length == 18;

    public static bool IBANBankCode(string input)
    {
        string text = CleanIBAN(input);
        string[] dutchBackCodes = ["INGB", "ABNA", "RABO"];

        foreach (string bankCode in dutchBackCodes)
        {
            if (text.Contains(bankCode))
            {
                return true;
            }
        }

        return false;
    }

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
