using System.ComponentModel.DataAnnotations;
using SafeVault.Models;
using SafeVault.Services;
using Xunit;

namespace SafeVault.Tests;

public class SecurityTests
{
    [Fact]
    public void UserInput_WithSqlInjectionPattern_IsRejectedByValidation()
    {
        var model = new UserInputModel { Username = "' OR '1'='1", Email = "test@example.com" };
        var validationResults = ValidateModel(model);
        Assert.NotEmpty(validationResults);
    }

    [Fact]
    public void UserInput_WithScriptTag_IsRejectedByValidation()
    {
        var model = new UserInputModel { Username = "<script>alert('xss')</script>", Email = "xss@example.com" };
        var validationResults = ValidateModel(model);
        Assert.NotEmpty(validationResults);
    }

    [Fact]
    public void UserInput_WithInvalidEmail_IsRejectedByValidation()
    {
        var model = new UserInputModel { Username = "valid_user", Email = "not-an-email" };
        var validationResults = ValidateModel(model);
        Assert.NotEmpty(validationResults);
    }

    [Fact]
    public void UserInput_WithValidData_PassesValidation()
    {
        var model = new UserInputModel { Username = "valid_user", Email = "valid@example.com" };
        var validationResults = ValidateModel(model);
        Assert.Empty(validationResults);
    }

    [Fact]
    public void AddUser_WithParameterizedQuery_SavesUserSafely()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var repository = new UserRepository($"Data Source={dbPath}");
        repository.InitializeDatabase();
        repository.AddUser(new UserInputModel { Username = "safeuser", Email = "safe@example.com" });
        var users = repository.GetAllUsers();
        Assert.Single(users);
        Assert.Equal("safeuser", users[0].Username);
        Assert.Equal("safe@example.com", users[0].Email);
    }

    [Fact]
    public void SearchUsers_WithSqlInjectionLikeInput_DoesNotReturnAllUsers()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");
        var repository = new UserRepository($"Data Source={dbPath}");
        repository.InitializeDatabase();
        repository.AddUser(new UserInputModel { Username = "alice", Email = "alice@example.com" });
        repository.AddUser(new UserInputModel { Username = "bob", Email = "bob@example.com" });
        var users = repository.SearchUsersByUsername("' OR '1'='1");
        Assert.Empty(users);
    }

    private static List<ValidationResult> ValidateModel(object model)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(model);
        Validator.TryValidateObject(model, context, results, validateAllProperties: true);
        return results;
    }
}
