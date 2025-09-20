using Dapper;
using SKA.Models;
using System.Data;

namespace SKA.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductCategory>> GetCategoriesAsync();
    }

    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnection _connection;

        public ProductRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            var sql = @"SELECT p.*, pc.CategoryName 
                       FROM Products p 
                       INNER JOIN ProductCategories pc ON p.CategoryId = pc.CategoryId 
                       WHERE p.IsActive = 1 
                       ORDER BY p.ProductName";
            return await _connection.QueryAsync<Product, ProductCategory, Product>(sql,
                (product, category) =>
                {
                    product.Category = category;
                    return product;
                },
                splitOn: "CategoryName");
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var sql = @"SELECT p.*, pc.* 
                       FROM Products p 
                       INNER JOIN ProductCategories pc ON p.CategoryId = pc.CategoryId 
                       WHERE p.ProductId = @Id";
            var result = await _connection.QueryAsync<Product, ProductCategory, Product>(sql,
                (product, category) =>
                {
                    product.Category = category;
                    return product;
                },
                new { Id = id },
                splitOn: "CategoryId");
            return result.FirstOrDefault();
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId)
        {
            var sql = "SELECT * FROM Products WHERE CategoryId = @CategoryId AND IsActive = 1 ORDER BY ProductName";
            return await _connection.QueryAsync<Product>(sql, new { CategoryId = categoryId });
        }

        public async Task<IEnumerable<ProductCategory>> GetCategoriesAsync()
        {
            var sql = "SELECT * FROM ProductCategories WHERE IsActive = 1 ORDER BY CategoryName";
            return await _connection.QueryAsync<ProductCategory>(sql);
        }

        public async Task<int> CreateAsync(Product entity)
        {
            var sql = @"INSERT INTO Products (ProductName, CategoryId, UnitPrice, Unit, Description, ExpiryDays) 
                       VALUES (@ProductName, @CategoryId, @UnitPrice, @Unit, @Description, @ExpiryDays);
                       SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _connection.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Product entity)
        {
            var sql = @"UPDATE Products SET 
                       ProductName = @ProductName, CategoryId = @CategoryId, UnitPrice = @UnitPrice,
                       Unit = @Unit, Description = @Description, ExpiryDays = @ExpiryDays, IsActive = @IsActive
                       WHERE ProductId = @ProductId";
            var affected = await _connection.ExecuteAsync(sql, entity);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "UPDATE Products SET IsActive = 0 WHERE ProductId = @Id";
            var affected = await _connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}
