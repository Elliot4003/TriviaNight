using Microsoft.AspNetCore.Mvc;
using TriviaNight.Extensions;
using TriviaNight.Interfaces;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using TriviaNight.Models;

namespace TriviaNight.Controllers;

public class AccountController : Controller
{
    private readonly IPasswordHelper _passwordHelper;
    private readonly IUserRepository _userRepository;

    public AccountController(
        IUserRepository userRepository,
        IPasswordHelper passwordHelper
        )
    {
        _userRepository = userRepository;
        _passwordHelper = passwordHelper;
    }

    [HttpGet]
    public async Task<IActionResult> Account()
    {
        var user = HttpContext.Session.Get<UserModel>("UserSession");

        // Si l'utilisateur n'est pas connecté, on redirige vers la page de login
        if (HttpContext.User.Identity.IsAuthenticated || user is null)
            return View("Login");

        return View(user);
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe)
    {
        var user = await _userRepository.GetUserAsync(email);

        if (user is null)
            throw new Exception("No user found with this mail address.");

        var passwordOK = _passwordHelper.Verify(password, user.PasswordHash);

        if (!passwordOK)
        {
            ViewBag.Error = "Incorrect mail address or password.";
            return View();
        }

        // Enregistrement côté serveur
        HttpContext.Session.Set("UserSession", user);

        // Enregistrement côté client
        if (rememberMe)
        {
            var claims = new List<Claim>()
            {
                new(ClaimTypes.Name, user.Username)
            };
            var claimsIdentity = new ClaimsIdentity(claims);
            await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(claimsIdentity), new AuthenticationProperties { IsPersistent = user.RememberMe });
        }

        return RedirectToAction("Categories", "Categories");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        // Déconnexion côté client
        await HttpContext.SignOutAsync("cookie");

        // Déconnexion côté serveur
        HttpContext.Session.Remove("UserSession");

        return RedirectToAction("Categories", "Categories");
    }

    [HttpPost]
    public async Task<IActionResult> Signin(string email, string username, string password, string passwordConfirm)
    {
        var emailExists = await _userRepository.EmailExistsAsync(email);
        var usernameExists = await _userRepository.UsernameExistsAsync(username);

        if (emailExists)
        {
            ViewBag.ErrorEmail = "An account already exists with this email address.";
            return View();
        }

        if (usernameExists)
        {
            ViewBag.ErrorUsername = "This username is already taken.";
            return View();
        }

        if (password != passwordConfirm)
        {
            ViewBag.ErrorPassword = "Passwords don't match.";
            return View();
        }

        // Si tous les contrôles sont OK, on créé l'utilisateur
        var user = new UserModel()
        {
            Email = email,
            Username = username,
            PasswordHash = _passwordHelper.Hash(password)
        };

        // Ajout de l'utilisateur
        await _userRepository.AddUserAsync(user);

        // Enregistrement côté serveur
        HttpContext.Session.Set("UserSession", user);

        return RedirectToAction("Categories", "Categories");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
