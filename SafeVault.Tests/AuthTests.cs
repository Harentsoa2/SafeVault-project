using SafeVault.Services;
using Xunit;

namespace SafeVault.Tests;

public class AuthTests
{
    [Fact]
    public void AuthenticateUser_WithValidCredentials_ReturnsUser()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var repository = new UserRepository($"Data Source={dbPath}");
        repository.InitializeDatabase();
        repository.AddAuthUser("testadmin", "Password123!", "admin");
        var user = repository.AuthenticateUser("testadmin", "Password123!");
        Assert.NotNull(user);
        Assert.Equal("testadmin", user!.Username);
        Assert.Equal("admin", user.Role);
    }

    [Fact]
    public void AuthenticateUser_WithInvalidPassword_ReturnsNull()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var repository = new UserRepository($"Data Source={dbPath}");
        repository.InitializeDatabase();
        repository.AddAuthUser("testuser", "Password123!", "user");
        var user = repository.AuthenticateUser("testuser", "WrongPassword");
        Assert.Null(user);
    }

    [Fact]
    public void Password_IsStoredAsHash_NotPlainText()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var repository = new UserRepository($"Data Source={dbPath}");
        repository.InitializeDatabase();
        repository.AddAuthUser("secureuser", "Password123!", "user");
        var user = repository.GetAuthUserByUsername("secureuser");
        Assert.NotNull(user);
        Assert.NotEqual("Password123!", user!.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", user.PasswordHash));
    }
}
