using System.Data;
using Dapper;

public class DapperReports
{
    private readonly IDbConnection _conn;
    public DapperReports(IDbConnection conn) => _conn = conn;

    public async Task<IEnumerable<dynamic>> GetKitchenLoadsAsync()
    {
        var sql = @"
            SELECT k.Id, k.Name,
                   COUNT(d.Id) AS DishCount
            FROM Kitchens k
            LEFT JOIN Dishes d ON d.KitchenId = k.Id
            GROUP BY k.Id, k.Name
            ORDER BY DishCount DESC;";
        return await _conn.QueryAsync(sql);
    }
}
