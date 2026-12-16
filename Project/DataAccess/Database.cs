using Dapper;
using Microsoft.Data.Sqlite;

public static class Database
{
    private static readonly string DatabasePath = ResolveDatabasePath();

    private static string ResolveDatabasePath()
    {
        string? projectDatabase = null;
        DirectoryInfo? directory = Directory.GetParent(AppContext.BaseDirectory);
        while (directory != null)
        {
            string path = Path.Combine(directory.FullName, "DataSources", "project.db");
            if (File.Exists(path)) projectDatabase = path;
            directory = directory.Parent;
        }

        return projectDatabase ?? Path.Combine(AppContext.BaseDirectory, "DataSources", "project.db");
    }

    public static SqliteConnection CreateConnection() => new($"Data Source={DatabasePath}");

    public static void Initialize()
    {
        using var connection = CreateConnection();
        connection.Open();

        // EnsureReservationSupportsHotSeats(connection); Created by Justin, potential AI

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS MenuItem (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                MENU TEXT,
                NAME TEXT NOT NULL,
                CATEGORY TEXT,
                UNITPRICE REAL NOT NULL,
                DESCRIPTION TEXT NOT NULL,
                ADULT INTEGER NOT NULL DEFAULT 0
            );
            CREATE TABLE IF NOT EXISTS ""Order"" (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                ReservationID INTEGER,
                TotalPrice REAL NOT NULL
            );
            CREATE TABLE IF NOT EXISTS OrderItem (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                OrderID INTEGER NOT NULL,
                MenuItemID INTEGER NOT NULL,
                Quantity INTEGER NOT NULL
            );");

        AddColumnIfMissing(connection, "User", "DATEOFBIRTH", "TEXT");
        AddColumnIfMissing(connection, "Reservation", "AdminMessage", "TEXT");
        AddColumnIfMissing(connection, "MenuItem", "MENU", "TEXT");
        AddColumnIfMissing(connection, "MenuItem", "NAME", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, "MenuItem", "CATEGORY", "TEXT");
        AddColumnIfMissing(connection, "MenuItem", "UNITPRICE", "REAL NOT NULL DEFAULT 0");
        AddColumnIfMissing(connection, "MenuItem", "DESCRIPTION", "TEXT NOT NULL DEFAULT ''");
        AddColumnIfMissing(connection, "MenuItem", "ADULT", "INTEGER NOT NULL DEFAULT 0");
        // AddColumnIfMissing(connection, "MenuItem", "IsViewable", "INTEGER NOT NULL DEFAULT 1"); Created by Justin, potential AI
        EnsureAdmin(connection);

        if (connection.ExecuteScalar<long>("SELECT COUNT(*) FROM MenuItem") == 0)
        {
            string seedPath = Path.Combine(AppContext.BaseDirectory, "DataSources", "menu-items.sql");
            connection.Execute(File.ReadAllText(seedPath));
        }

        // Created by Justin, potential AI
        // EnsureChefSpecialMenuItems(connection);
    }

    // Created by Justin, potential AI
    // private static void EnsureChefSpecialMenuItems(SqliteConnection connection)
    // {
    //     connection.Execute(@"
    //         INSERT INTO MenuItem (MENU, NAME, CATEGORY, UNITPRICE, DESCRIPTION, ADULT, IsViewable)
    //         SELECT 'chefspecial', 'Chef''s Special - 2 gangen', 'Chef''s Special', 25.0,
    //                'Een verrassingsmenu met twee gangen, samengesteld door de chef.', 0, 1
    //         WHERE NOT EXISTS (
    //             SELECT 1 FROM MenuItem
    //             WHERE MENU = 'chefspecial' AND NAME = 'Chef''s Special - 2 gangen'
    //         );

    //         INSERT INTO MenuItem (MENU, NAME, CATEGORY, UNITPRICE, DESCRIPTION, ADULT, IsViewable)
    //         SELECT 'chefspecial', 'Chef''s Special - 3 gangen', 'Chef''s Special', 30.0,
    //                'Een verrassingsmenu met drie gangen, samengesteld door de chef.', 0, 1
    //         WHERE NOT EXISTS (
    //             SELECT 1 FROM MenuItem
    //             WHERE MENU = 'chefspecial' AND NAME = 'Chef''s Special - 3 gangen'
    //         );

    //         UPDATE MenuItem
    //         SET DESCRIPTION = 'Een verrassingsmenu met twee gangen, samengesteld door de chef.'
    //         WHERE MENU = 'chefspecial' AND NAME = 'Chef''s Special - 2 gangen';

    //         UPDATE MenuItem
    //         SET DESCRIPTION = 'Een verrassingsmenu met drie gangen, samengesteld door de chef.'
    //         WHERE MENU = 'chefspecial' AND NAME = 'Chef''s Special - 3 gangen';");
    // }

    private static void EnsureAdmin(SqliteConnection connection)
    {
        const string email = "admin@admin.com";
        string password = BCrypt.Net.BCrypt.HashPassword(email);
        connection.Execute(@"
            INSERT INTO User (email, password, firstName, lastName, phonenumber, role, DateOfBirth)
            SELECT @Email, @Password, 'Test', 'Admin', '0000000000', 'Admin', '2000-01-01'
            WHERE NOT EXISTS (SELECT 1 FROM User WHERE email = @Email)", new { Email = email, Password = password });
    }

    private static void AddColumnIfMissing(SqliteConnection connection, string table, string column, string type)
    {
        bool exists = connection.Query<(int Id, string Name, string Type, int NotNull, string DefaultValue, int PrimaryKey)>($"PRAGMA table_info(\"{table}\")")
            .Any(item => item.Name.Equals(column, StringComparison.OrdinalIgnoreCase));
        if (!exists) connection.Execute($"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {type}");
    }

    // Created by Justin, potential AI
    // private static void EnsureReservationSupportsHotSeats(SqliteConnection connection)
    // {
    //     var columns = connection.Query<(int Cid, string Name, string Type, int NotNull, string? DefaultValue, int Pk)>(
    //         "PRAGMA table_info(Reservation)");
    //     bool hasHotSeatIds = columns.Any(column => column.Name.Equals("HotSeatIDs", StringComparison.OrdinalIgnoreCase));
    //     bool tableIdIsRequired = columns.FirstOrDefault(column => column.Name.Equals("TableID", StringComparison.OrdinalIgnoreCase)).NotNull != 0;
    //     if (hasHotSeatIds && !tableIdIsRequired) return;

    //     connection.Execute("PRAGMA foreign_keys = OFF");
    //     using var transaction = connection.BeginTransaction();
    //     connection.Execute(@"
    //         CREATE TABLE Reservation_new (
    //             ID INTEGER PRIMARY KEY AUTOINCREMENT,
    //             Timeslot TEXT NOT NULL,
    //             Date DATETIME NOT NULL,
    //             PartySize INTEGER NOT NULL,
    //             UserID INTEGER NOT NULL,
    //             TableID INTEGER NULL,
    //             HotSeatIDs TEXT NULL,
    //             FOREIGN KEY (UserID) REFERENCES User (ID),
    //             FOREIGN KEY (TableID) REFERENCES ""Table"" (ID)
    //         )", transaction: transaction);

    //     string existingHotSeatIds = hasHotSeatIds ? "HotSeatIDs" : "NULL";
    //     connection.Execute($@"
    //         INSERT INTO Reservation_new (ID, Timeslot, Date, PartySize, UserID, TableID, HotSeatIDs)
    //         SELECT ID, Timeslot, Date, PartySize, UserID, TableID, {existingHotSeatIds}
    //         FROM Reservation", transaction: transaction);
    //     connection.Execute("DROP TABLE Reservation", transaction: transaction);
    //     connection.Execute("ALTER TABLE Reservation_new RENAME TO Reservation", transaction: transaction);
    //     transaction.Commit();
    //     connection.Execute("PRAGMA foreign_keys = ON");
    // }
}
