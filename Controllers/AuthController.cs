using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using KullaniciKayitProjesi.Models;
using KullaniciKayitProjesi.Services;

namespace KullaniciKayitProjesi.Controllers;

public class AuthController : Controller
{
    private readonly UserService _userService;
    private readonly JwtService _jwtService;

    public AuthController(UserService userService, JwtService jwtService)
    {
        _userService = userService;
        _jwtService = jwtService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userService.ValidateUserAsync(model.Email, model.Password);
        
        if (user == null)
        {
            ModelState.AddModelError("", "Email veya şifre hatalı");
            return View(model);
        }

        var token = _jwtService.GenerateToken(user);
        
        // Set JWT token in cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(1)
        };
        
        Response.Cookies.Append("jwt", token, cookieOptions);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (await _userService.EmailExistsAsync(model.Email))
        {
            ModelState.AddModelError("Email", "Bu email adresi zaten kayıtlı");
            return View(model);
        }

        var user = await _userService.CreateUserAsync(model);
        var token = _jwtService.GenerateToken(user);

        // Set JWT token in cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddHours(1)
        };
        
        Response.Cookies.Append("jwt", token, cookieOptions);

        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    [Authorize]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("jwt");
        return RedirectToAction("Index", "Home");
    }
} 