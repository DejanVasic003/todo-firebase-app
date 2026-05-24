using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TodoFirebaseApp.Services;

namespace TodoFirebaseApp.Controllers;

public class AccountController : Controller
{
    private readonly FirestoreService _firestoreService;

    public AccountController(FirestoreService firestoreService)
    {
        _firestoreService = firestoreService;
    }

    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
public async Task<IActionResult> Register(string email, string password)
{
    var existingUser = await _firestoreService.GetUserByEmailAsync(email);

    if (existingUser != null)
    {
        ViewBag.Error = "Korisnik sa ovim emailom već postoji.";
        return View();
    }

    await _firestoreService.RegisterUserAsync(email, password);

    TempData["Success"] = "Nalog je uspešno kreiran. Sada se uloguj.";

    return RedirectToAction("Login");
}
    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        var user = await _firestoreService.GetUserByEmailAsync(email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            ViewBag.Error = "Pogrešan email ili lozinka.";
            return View();
        }

        await SignInUser(user.Id!, user.Email);

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();

        return RedirectToAction("Login");
    }

    private async Task SignInUser(string userId, string email)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity)
        );
    }
}