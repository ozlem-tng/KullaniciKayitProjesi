using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using KullaniciKayitProjesi.Models;
using KullaniciKayitProjesi.Services;

namespace KullaniciKayitProjesi.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly UptimeService _uptimeService;
    private readonly UserService _userService;
    private readonly RateLimitService _rateLimitService;

    public DashboardController(UptimeService uptimeService, UserService userService, RateLimitService rateLimitService)
    {
        _uptimeService = uptimeService;
        _userService = userService;
        _rateLimitService = rateLimitService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Auth");

        var uptimes = await _uptimeService.GetUserUptimesAsync(userId);
        var user = await _userService.GetUserByIdAsync(userId);
        
        ViewBag.UserName = $"{user?.FirstName} {user?.LastName}";
        return View(uptimes);
    }

    [HttpGet]
    public IActionResult AddUptime()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddUptime(UptimeViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Auth");

        await _uptimeService.CreateUptimeAsync(userId, model);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> DeleteUptime(string id)
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Auth");

        await _uptimeService.DeleteUptimeAsync(userId, id);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> CheckUptimeNow(string id)
    {
        var userId = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(userId))
            return Json(new { success = false, message = "Unauthorized" });

        // Rate limiting check
        if (!_rateLimitService.IsRequestAllowed(userId))
        {
            var remainingSeconds = _rateLimitService.GetRemainingCooldownSeconds(userId);
            return Json(new { 
                success = false, 
                message = $"Çok hızlı! {Math.Ceiling(remainingSeconds)} saniye sonra tekrar deneyin.",
                rateLimited = true,
                remainingSeconds = Math.Ceiling(remainingSeconds)
            });
        }

        try
        {
            var (isActive, responseTime, statusCode) = await _uptimeService.CheckSingleUptimeAsync(id, userId);
            
            return Json(new { 
                success = true, 
                isActive = isActive,
                responseTime = responseTime,
                statusCode = statusCode,
                message = isActive ? "Site aktif!" : "Site erişilemez!"
            });
        }
        catch (ArgumentException)
        {
            return Json(new { success = false, message = "Uptime bulunamadı veya erişim reddedildi" });
        }
        catch (Exception)
        {
            return Json(new { success = false, message = "Kontrol sırasında bir hata oluştu" });
        }
    }
} 