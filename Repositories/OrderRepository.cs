using Dapper;
using SKA.Models;
using System.Data;

namespace SKA.Repositories
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetByShopAsync(int shopId);
        Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<Order>> GetPendingOrdersAsync();
        Task<Order> GetOrderWithDetailsAsync(int orderId);
        Task<bool> UpdateStatusAsync(int orderId, string status);
    }

    public class OrderRepository : IOrderRepository
    {
        private readonly IDbConnection _connection;

        public OrderRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            var sql = @"SELECT o.*, s.ShopName, u.FullName as CreatedByName
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       INNER JOIN Users u ON o.CreatedBy = u.UserId
                       ORDER BY o.OrderDate DESC";
            return await _connection.QueryAsync<Order, Shop, User, Order>(sql,
                (order, shop, user) =>
                {
                    order.Shop = shop;
                    order.CreatedByUser = user;
                    return order;
                },
                splitOn: "ShopName,CreatedByName");
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            var sql = @"SELECT o.*, s.*, u.*
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       INNER JOIN Users u ON o.CreatedBy = u.UserId
                       WHERE o.OrderId = @Id";

            var result = await _connection.QueryAsync<Order, Shop, User, Order>(sql,
                (order, shop, user) =>
                {
                    order.Shop = shop;
                    order.CreatedByUser = user;
                    return order;
                },
                new { Id = id },
                splitOn: "ShopId,UserId");
            return result.FirstOrDefault();
        }

        public async Task<Order> GetOrderWithDetailsAsync(int orderId)
        {
            var sql = @"SELECT o.*, s.ShopName, u.FullName as CreatedByName,
                              od.*, p.ProductName
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       INNER JOIN Users u ON o.CreatedBy = u.UserId
                       LEFT JOIN OrderDetails od ON o.OrderId = od.OrderId
                       LEFT JOIN Products p ON od.ProductId = p.ProductId
                       WHERE o.OrderId = @OrderId";

            var orderDictionary = new Dictionary<int, Order>();

            var result = await _connection.QueryAsync<Order, Shop, User, OrderDetail, Product, Order>(
                sql,
                (order, shop, user, orderDetail, product) =>
                {
                    if (!orderDictionary.TryGetValue(order.OrderId, out var orderEntry))
                    {
                        orderEntry = order;
                        orderEntry.Shop = shop;
                        orderEntry.CreatedByUser = user;
                        orderEntry.OrderDetails = new List<OrderDetail>();
                        orderDictionary.Add(orderEntry.OrderId, orderEntry);
                    }

                    if (orderDetail != null)
                    {
                        orderDetail.Product = product;
                        orderEntry.OrderDetails.Add(orderDetail);
                    }

                    return orderEntry;
                },
                new { OrderId = orderId },
                splitOn: "ShopName,CreatedByName,OrderDetailId,ProductName");

            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Order>> GetByShopAsync(int shopId)
        {
            var sql = @"SELECT o.*, s.ShopName, u.FullName as CreatedByName
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       INNER JOIN Users u ON o.CreatedBy = u.UserId
                       WHERE o.ShopId = @ShopId
                       ORDER BY o.OrderDate DESC";
            return await _connection.QueryAsync<Order, Shop, User, Order>(sql,
                (order, shop, user) =>
                {
                    order.Shop = shop;
                    order.CreatedByUser = user;
                    return order;
                },
                new { ShopId = shopId },
                splitOn: "ShopName,CreatedByName");
        }

        public async Task<IEnumerable<Order>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            var sql = @"SELECT o.*, s.ShopName
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       WHERE CAST(o.OrderDate AS DATE) BETWEEN @FromDate AND @ToDate
                       ORDER BY o.OrderDate DESC";
            return await _connection.QueryAsync<Order, Shop, Order>(sql,
                (order, shop) =>
                {
                    order.Shop = shop;
                    return order;
                },
                new { FromDate = fromDate.Date, ToDate = toDate.Date },
                splitOn: "ShopName");
        }

        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            var sql = @"SELECT o.*, s.ShopName
                       FROM Orders o
                       INNER JOIN Shops s ON o.ShopId = s.ShopId
                       WHERE o.Status = 'Pending'
                       ORDER BY o.OrderDate";
            return await _connection.QueryAsync<Order, Shop, Order>(sql,
                (order, shop) =>
                {
                    order.Shop = shop;
                    return order;
                },
                splitOn: "ShopName");
        }

        public async Task<int> CreateAsync(Order entity)
        {
            using var transaction = _connection.BeginTransaction();
            try
            {
                var sql = @"INSERT INTO Orders (ShopId, DeliveryDate, TotalAmount, Status, CreatedBy, Remarks) 
                           VALUES (@ShopId, @DeliveryDate, @TotalAmount, @Status, @CreatedBy, @Remarks);
                           SELECT CAST(SCOPE_IDENTITY() as int)";

                var orderId = await _connection.QuerySingleAsync<int>(sql, entity, transaction);

                // Insert order details
                foreach (var detail in entity.OrderDetails)
                {
                    detail.OrderId = orderId;
                    var detailSql = @"INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice)
                                     VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)";
                    await _connection.ExecuteAsync(detailSql, detail, transaction);
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> UpdateAsync(Order entity)
        {
            var sql = @"UPDATE Orders SET 
                       ShopId = @ShopId, DeliveryDate = @DeliveryDate, TotalAmount = @TotalAmount,
                       Status = @Status, Remarks = @Remarks
                       WHERE OrderId = @OrderId";
            var affected = await _connection.ExecuteAsync(sql, entity);
            return affected > 0;
        }

        public async Task<bool> UpdateStatusAsync(int orderId, string status)
        {
            var sql = "UPDATE Orders SET Status = @Status WHERE OrderId = @OrderId";
            var affected = await _connection.ExecuteAsync(sql, new { OrderId = orderId, Status = status });
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "UPDATE Orders SET Status = 'Cancelled' WHERE OrderId = @Id";
            var affected = await _connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}