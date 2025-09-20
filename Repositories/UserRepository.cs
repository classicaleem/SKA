using Dapper;
using SKA.Models;
using System.Data;

namespace SKA.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByUsernameAsync(string username);
        Task<bool> ValidateLoginAsync(string username, string password);
        Task<IEnumerable<User>> GetByRoleAsync(string role);
    }

    public class UserRepository : IUserRepository
    {
        private readonly IDbConnection _connection;

        public UserRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            var sql = "SELECT * FROM Users WHERE IsActive = 1 ORDER BY FullName";
            return await _connection.QueryAsync<User>(sql);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM Users WHERE UserId = @Id";
            return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            var sql = "SELECT * FROM Users WHERE Username = @Username AND IsActive = 1";
            return await _connection.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<bool> ValidateLoginAsync(string username, string password)
        {
            var sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username AND Password = @Password AND IsActive = 1";
            var count = await _connection.ExecuteScalarAsync<int>(sql, new { Username = username, Password = password });

            if (count > 0)
            {
                // Update last login date
                var updateSql = "UPDATE Users SET LastLoginDate = GETDATE() WHERE Username = @Username";
                await _connection.ExecuteAsync(updateSql, new { Username = username });
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<User>> GetByRoleAsync(string role)
        {
            var sql = "SELECT * FROM Users WHERE Role = @Role AND IsActive = 1 ORDER BY FullName";
            return await _connection.QueryAsync<User>(sql, new { Role = role });
        }

        public async Task<int> CreateAsync(User entity)
        {
            var sql = @"INSERT INTO Users (Username, Password, FullName, Email, Phone, Role, IsActive) 
                       VALUES (@Username, @Password, @FullName, @Email, @Phone, @Role, @IsActive);
                       SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _connection.QuerySingleAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(User entity)
        {
            var sql = @"UPDATE Users SET 
                       Username = @Username, Password = @Password, FullName = @FullName,
                       Email = @Email, Phone = @Phone, Role = @Role, IsActive = @IsActive
                       WHERE UserId = @UserId";
            var affected = await _connection.ExecuteAsync(sql, entity);
            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "UPDATE Users SET IsActive = 0 WHERE UserId = @Id";
            var affected = await _connection.ExecuteAsync(sql, new { Id = id });
            return affected > 0;
        }
    }
}
