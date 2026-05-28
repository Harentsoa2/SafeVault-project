using Microsoft.Data.Sqlite;
using SafeVault.Models;

namespace SafeVault.Services;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository()
    {
        _connectionString = "Data Source=safevault.db";
    }

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var usersCommand = connection.CreateCommand();
        usersCommand.CommandText =
        @"
        CREATE TABLE IF NOT EXISTS Users (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL,
            Email TEXT NOT NULL UNIQUE
        );
        ";
        usersCommand.ExecuteNonQuery();

        using var authCommand = connection.CreateCommand();
        authCommand.CommandText =
        @"
        CREATE TABLE IF NOT EXISTS AuthUsers (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            PasswordHash TEXT NOT NULL,
            Role TEXT NOT NULL
        );
        ";
        authCommand.ExecuteNonQuery();
    }

    public void AddUser(UserInputModel user)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
        @"
        INSERT INTO Users (Username, Email)
        VALUES (@Username, @Email);
        ";
        command.Parameters.AddWithValue("@Username", user.Username.Trim());
        command.Parameters.AddWithValue("@Email", user.Email.Trim().ToLowerInvariant());
        command.ExecuteNonQuery();
    }

    public List<UserInputModel> GetAllUsers()
    {
        var users = new List<UserInputModel>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
        @"
        SELECT Username, Email
        FROM Users
        ORDER BY Username ASC;
        ";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new UserInputModel
            {
                Username = reader.GetString(0),
                Email = reader.GetString(1)
            });
        }
        return users;
    }

    public List<UserInputModel> SearchUsersByUsername(string username)
    {
        var users = new List<UserInputModel>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
        @"
        SELECT Username, Email
        FROM Users
        WHERE Username LIKE @Username
        ORDER BY Username ASC;
        ";
        command.Parameters.AddWithValue("@Username", $"%{username.Trim()}%");
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new UserInputModel
            {
                Username = reader.GetString(0),
                Email = reader.GetString(1)
            });
        }
        return users;
    }

    public void AddAuthUser(string username, string password, string role)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        using var command = connection.CreateCommand();
        command.CommandText =
        @"
        INSERT INTO AuthUsers (Username, PasswordHash, Role)
        VALUES (@Username, @PasswordHash, @Role);
        ";
        command.Parameters.AddWithValue("@Username", username.Trim());
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@Role", role.Trim().ToLowerInvariant());
        command.ExecuteNonQuery();
    }

    public AuthUser? GetAuthUserByUsername(string username)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
        @"
        SELECT Id, Username, PasswordHash, Role
        FROM AuthUsers
        WHERE Username = @Username;
        ";
        command.Parameters.AddWithValue("@Username", username.Trim());
        using var reader = command.ExecuteReader();
        if (!reader.Read()) return null;
        return new AuthUser
        {
            Id = reader.GetInt32(0),
            Username = reader.GetString(1),
            PasswordHash = reader.GetString(2),
            Role = reader.GetString(3)
        };
    }

    public AuthUser? AuthenticateUser(string username, string password)
    {
        var user = GetAuthUserByUsername(username);
        if (user == null) return null;
        return BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) ? user : null;
    }

    public void SeedDefaultUsers()
    {
        if (GetAuthUserByUsername("admin") == null)
        {
            AddAuthUser("admin", "Admin123!", "admin");
        }
        if (GetAuthUserByUsername("normaluser") == null)
        {
            AddAuthUser("normaluser", "User123!", "user");
        }
    }
}
