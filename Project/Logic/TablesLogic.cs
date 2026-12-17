public static class TableLogic
{
    public static List<TableModel> GetAllTables()
    {
        return TableAccess.GetAll();
    }

    public static TableModel? GetTableById(int id)
    {
        return TableAccess.GetById(id);
    }
}
