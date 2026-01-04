using Dapper;
using MISA.Core.Entities;
using MISA.Core.Interfaces.Repository;
using MySqlConnector;

namespace MISA.Infrastructure.Repositories;

public class UserRepository(string connectionString) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"
            SELECT id AS Id, username AS UserName, email AS Email, 
                   password_hash AS PasswordHash, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM users WHERE id = @Id;";
        
        return await connection.QuerySingleOrDefaultAsync<User>(query, new { Id = id.ToString() });
    }

    public async Task<User?> GetByUserNameAsync(string userName)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"
            SELECT id AS Id, username AS UserName, email AS Email, 
                   password_hash AS PasswordHash, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM users WHERE username = @UserName";
        
        return await connection.QuerySingleOrDefaultAsync<User>(query, new { UserName = userName });
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"
            SELECT id AS Id, username AS UserName, email AS Email, 
                   password_hash AS PasswordHash, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM users WHERE email = @Email";
        
        return await connection.QuerySingleOrDefaultAsync<User>(query, new { Email = email });
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"
            SELECT id AS Id, username AS UserName, email AS Email, 
                   password_hash AS PasswordHash, is_active AS IsActive,
                   created_at AS CreatedAt, updated_at AS UpdatedAt
            FROM users";
        
        return await connection.QueryAsync<User>(query);
    }

    public async Task<Guid> CreateAsync(User user)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        var id = Guid.NewGuid();
        const string query = @"
            INSERT INTO users (id, username, email, password_hash, is_active, created_at, updated_at)
            VALUES (@Id, @UserName, @Email, @PasswordHash, @IsActive, @CreatedAt, @UpdatedAt)";
        
        await connection.ExecuteAsync(query, new
        {
            Id = id.ToString(),
            user.UserName,
            user.Email,
            user.PasswordHash,
            user.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        return id;
    }

    public async Task<bool> UpdateAsync(User user)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"
            UPDATE users 
            SET username = @UserName, email = @Email, is_active = @IsActive, updated_at = @UpdatedAt
            WHERE id = @Id";
        
        var rowsAffected = await connection.ExecuteAsync(query, new
        {
            Id = user.Id.ToString(),
            user.UserName,
            user.Email,
            user.IsActive,
            UpdatedAt = DateTime.UtcNow
        });

        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"DELETE FROM users WHERE id = @Id";
        var rowsAffected = await connection.ExecuteAsync(query, new { Id = id.ToString() });

        return rowsAffected > 0;
    }

    public async Task<bool> ExistsByUserNameAsync(string userName)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"SELECT COUNT(1) FROM users WHERE username = @UserName";
        var count = await connection.ExecuteScalarAsync<int>(query, new { UserName = userName });

        return count > 0;
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        const string query = @"SELECT COUNT(1) FROM users WHERE email = @Email";
        var count = await connection.ExecuteScalarAsync<int>(query, new { Email = email });

        return count > 0;
    }
}
