using Dapper;
using SKA.Models;
using System.Data;

namespace SKA.Repositories
{
    public interface IShopRepository : IRepository<Shop>
    {
        Task<IEnumerable<Shop>> GetBySalesmanAsync(int salesmanId);
        Task<bool> UpdateBalanceAsync(int shopId, decimal amount, string operation);
        Task<IEnumerable<Shop>> GetShopsWithOutstandingAsync();
    }

    public class ShopRepository : IShopRepository
    {
        private readonly IDbConnection _connection;

        public ShopRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Shop>> GetAllAsync()
        {
            var sql = @"SELECT s.*, u.FullName as SalesmanName 
                       FROM Shops s 
                       LEFT JOIN Users u ON s.SalesmanId = u.UserId 
                       WHERE s.IsActive = 1 
                       ORDER BY s.ShopName";
            return await _connection.QueryAsync<Shop, string, Shop>(sql,
                (shop, salesmanName) =>
                {
                    shop.Salesman = new User { FullName = salesmanName };
                    return shop;
                },
                splitOn: "SalesmanName");
        }

        public async Task<Shop> GetByIdAsync(int id)
        {
            var sql = @"SELECT s.*, u.* 
                       FROM Shops s 
                       LEFT JOIN Users u ON s.SalesmanId = u.UserId 
                       WHERE s.ShopId = @Id";

            var shopDictionary = new Dictionary<int, Shop>();

            var result = await _connection.QueryAsync<Shop, User, Shop>(
                sql,
                (shop, salesman) =>
                {
                    if (!shopDictionary.TryGetValue(shop.ShopId, out var shopEntry))
                    {
                        shopEntry = shop;
                        shopDictionary.Add(shopEntry.ShopId, shopEntry);
                    }
                    shopEntry.Salesman = salesman;
                    return shopEntry;
                },
                new { Id = id },
                splitOn: "UserId");

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Shop>> GetBySalesmanAsync(int salesmanId)
        {
            var sql = "EXEC sp_GetShopsBySalesman @SalesmanId";
            return await _connection.QueryAsync<Shop>(sql, new { SalesmanId = salesmanId });
        }

        public async Task<bool> UpdateBalanceAsync(int shopId, decimal amount, string operation)
        {
            var sql = "EXEC sp_UpdateShopBalance @ShopId, @Amount, @Operation";
            var affected = await _connection.ExecuteAsync(sql, new { ShopId = shopId, Amount = amount, Operation = operation });
            return affected > 0;
        }

        public async Task<IEnumerable<Shop>> GetShopsWithOutstandingAsync()
        {
            var sql = "SELECT * FROM vw_ShopOutstanding WHERE CurrentBalance > 0";
            return await _connection.QueryAsync<Shop>(sql);
        }

        public async Task<int> CreateAsync(Shop entity)
        {
            var sql = @"INSERT INTO Shops (ShopName, OwnerName, Address, City, Phone, Email, CreditLimit, SalesmanId) 
                       VALUES (@ShopName, @OwnerName, @Address, @City, @Phone, @Email, @CreditLimit, @SalesmanId);
                       SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _connection.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Shop entity)
        {
            var sql = @"UPDATE Shops SET 
                       ShopName = @ShopName, OwnerName = @OwnerName, Address = @Address,
                       City = @City, Phone = @Phone, Email = @Email, CreditLimit = @CreditLimit,
                       SalesmanId = @SalesmanId, IsActive = @IsActive
                       WHERE ShopId = @ShopId";
            var affected = await _connection.ExecuteAsync(sql, entity);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "UPDATE Shops SET IsActive = 0 WHERE ShopId = @Id";
            var affected = await _connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}