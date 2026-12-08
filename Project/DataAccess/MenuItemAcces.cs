using Dapper;

public static class MenuItemAccess
{
    private static readonly string _table = "MenuItem";

    public static List<MenuItemModel> GetAll()
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        return connection.Query<MenuItemModel>(@"
            SELECT ID AS Id, MENU AS Menu, NAME AS Name, CATEGORY AS Category,
                   CAST(UNITPRICE AS REAL) AS UnitPrice, DESCRIPTION AS Description, ADULT AS Adult, IsViewable
            FROM MenuItem
            ORDER BY CATEGORY, ID").ToList();
    }

    public static int Update(MenuItemModel item)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        string query = $"UPDATE {_table} SET MENU=@Menu, NAME=@Name, CATEGORY=@Category, UNITPRICE=@UnitPrice, DESCRIPTION=@Description, ADULT=@Adult, IsViewable=@IsViewable WHERE ID=@Id";
        return connection.Execute(query, item);
    }

    public static MenuItemModel? FindById(int id)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        return connection.QueryFirstOrDefault<MenuItemModel>(
            "SELECT * FROM MenuItem WHERE ID = @Id", new { Id = id });
    }

    public static List<ReservationModel> GetAffectedReservations(int menuItemId)
    {
        const string query = @"
            SELECT DISTINCT r.*
            FROM Reservation r
            JOIN ""Order"" o ON o.ReservationID = r.ID
            JOIN OrderItem oi ON oi.OrderID = o.ID
            WHERE oi.MenuItemID = @MenuItemId";

        using var connection = Database.CreateConnection();
        connection.Open();
        return connection.Query<ReservationModel>(query, new { MenuItemId = menuItemId }).ToList();
    }

    public static void Delete(int menuItemId, string? adminMessage)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        if (!string.IsNullOrWhiteSpace(adminMessage))
        {
            connection.Execute(@"
                UPDATE Reservation
                SET AdminMessage = @AdminMessage
                WHERE ID IN (
                    SELECT DISTINCT o.ReservationID
                    FROM ""Order"" o
                    JOIN OrderItem oi ON oi.OrderID = o.ID
                    WHERE oi.MenuItemID = @MenuItemId
                )", new { AdminMessage = adminMessage, MenuItemId = menuItemId }, transaction);
        }

        connection.Execute("DELETE FROM OrderItem WHERE MenuItemID = @MenuItemId", new { MenuItemId = menuItemId }, transaction);

        connection.Execute(@"
            UPDATE ""Order""
            SET TotalPrice = COALESCE((
                SELECT SUM(OrderItem.Quantity * MenuItem.UNITPRICE)
                FROM OrderItem
                JOIN MenuItem ON MenuItem.ID = OrderItem.MenuItemID
                WHERE OrderItem.OrderID = ""Order"".ID
            ), 0)", transaction: transaction);

        connection.Execute($"DELETE FROM {_table} WHERE ID = @MenuItemId", new { MenuItemId = menuItemId }, transaction);

        transaction.Commit();
    }
}
