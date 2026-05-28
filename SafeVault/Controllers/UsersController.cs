using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Controllers;

[Authorize]
public class UsersController : Controller
{
    private readonly UserRepository _repository;
    private readonly ILogger<UsersController> _logger;

    public UsersController(UserRepository repository, ILogger<UsersController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(UserInputModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            _repository.AddUser(model);
            return RedirectToAction("Success");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while saving a user.");
            ModelState.AddModelError("", "An error occurred while saving the user.");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Success()
    {
        var users = _repository.GetAllUsers();
        return View(users);
    }

    [HttpGet]
    public IActionResult Search(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return View("Success", _repository.GetAllUsers());
        }
        var users = _repository.SearchUsersByUsername(username);
        return View("Success", users);
    }
}
