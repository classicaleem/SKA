using Dapper;
using SKA.Models;
using System.Data;

namespace SKA.Repositories
{
    public interface IPaymentRepository : IRepository<Payment>
    {
        Task<IEnumerable<Payment>> GetByShopAsync(int shopId);
        Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<decimal> GetTotalPaymentsByShopAsync(int shopId);
    }

    public class PaymentRepository : IPaymentRepository
    {
        private readonly IDbConnection _connection;

        public PaymentRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            var sql = @"SELECT p.*, s.ShopName, o.OrderId as OrderNumber, u.FullName as CreatedByName
                       FROM Payments p
                       INNER JOIN Shops s ON p.ShopId = s.ShopId
                       LEFT JOIN Orders o ON p.OrderId = o.OrderId
                       INNER JOIN Users u ON p.CreatedBy = u.UserId
                       ORDER BY p.PaymentDate DESC";
            return await _connection.QueryAsync<Payment, Shop, Order, User, Payment>(sql,
                (payment, shop, order, user) =>
                {
                    payment.Shop = shop;
                    payment.Order = order;
                    payment.CreatedByUser = user;
                    return payment;
                },
                splitOn: "ShopName,OrderNumber,CreatedByName");
        }

        public async Task<Payment> GetByIdAsync(int id)
        {
            var sql = @"SELECT p.*, s.*, o.*, u.*
                       FROM Payments p
                       INNER JOIN Shops s ON p.ShopId = s.ShopId
                       LEFT JOIN Orders o ON p.OrderId = o.OrderId
                       INNER JOIN Users u ON p.CreatedBy = u.UserId
                       WHERE p.PaymentId = @Id";

            var result = await _connection.QueryAsync<Payment, Shop, Order, User, Payment>(sql,
                (payment, shop, order, user) =>
                {
                    payment.Shop = shop;
                    payment.Order = order;
                    payment.CreatedByUser = user;
                    return payment;
                },
                new { Id = id },
                splitOn: "ShopId,OrderId,UserId");
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Payment>> GetByShopAsync(int shopId)
        {
            var sql = @"SELECT p.*, s.ShopName, o.OrderId as OrderNumber
                       FROM Payments p
                       INNER JOIN Shops s ON p.ShopId = s.ShopId
                       LEFT JOIN Orders o ON p.OrderId = o.OrderId
                       WHERE p.ShopId = @ShopId
                       ORDER BY p.PaymentDate DESC";
            return await _connection.QueryAsync<Payment, Shop, Order, Payment>(sql,
                (payment, shop, order) =>
                {
                    payment.Shop = shop;
                    payment.Order = order;
                    return payment;
                },
                new { ShopId = shopId },
                splitOn: "ShopName,OrderNumber");
        }

        public async Task<IEnumerable<Payment>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            var sql = @"SELECT p.*, s.ShopName
                       FROM Payments p
                       INNER JOIN Shops s ON p.ShopId = s.ShopId
                       WHERE CAST(p.PaymentDate AS DATE) BETWEEN @FromDate AND @ToDate
                       ORDER BY p.PaymentDate DESC";
            return await _connection.QueryAsync<Payment, Shop, Payment>(sql,
                (payment, shop) =>
                {
                    payment.Shop = shop;
                    return payment;
                },
                new { FromDate = fromDate.Date, ToDate = toDate.Date },
                splitOn: "ShopName");
        }

        public async Task<decimal> GetTotalPaymentsByShopAsync(int shopId)
        {
            var sql = "SELECT ISNULL(SUM(Amount), 0) FROM Payments WHERE ShopId = @ShopId";
            return await _connection.ExecuteScalarAsync<decimal>(sql, new { ShopId = shopId });
        }

        public async Task<int> CreateAsync(Payment entity)
        {
            using var transaction = _connection.BeginTransaction();
            try
            {
                var sql = @"INSERT INTO Payments (ShopId, OrderId, Amount, PaymentDate, PaymentType, ReferenceNumber, CreatedBy, Remarks) 
                           VALUES (@ShopId, @OrderId, @Amount, @PaymentDate, @PaymentType, @ReferenceNumber, @CreatedBy, @Remarks);
                           SELECT CAST(SCOPE_IDENTITY() as int)";

                var paymentId = await _connection.QuerySingleAsync<int>(sql, entity, transaction);

                // Update shop balance
                await _connection.ExecuteAsync("EXEC sp_UpdateShopBalance @ShopId, @Amount, 'SUBTRACT'",
                    new { ShopId = entity.ShopId, Amount = entity.Amount }, transaction);

                transaction.Commit();
                return paymentId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Payment entity)
        {
            var sql = @"UPDATE Payments SET 
                       Amount = @Amount, PaymentDate = @PaymentDate, PaymentType = @PaymentType,
                       ReferenceNumber = @ReferenceNumber, Remarks = @Remarks
                       WHERE PaymentId = @PaymentId";
            var affected = await _connection.ExecuteAsync(sql, entity);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            // Soft delete by marking as cancelled
            var sql = "UPDATE Payments SET Remarks = CONCAT(Remarks, ' [CANCELLED]') WHERE PaymentId = @Id";
            var affected = await _connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}