using Microsoft.AspNetCore.Mvc;
using ECommerceWebApp.Services;
using ECommerceData.Models;

public class AccountController : Controller
{
    private readonly ApiService _apiService;

    public AccountController(ApiService apiService)
    {
        _apiService = apiService;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(ECommerceData.Models.User user)
    {
        if (!ModelState.IsValid) return View(user);
        var result = await _apiService.Register(user);
        if (result != null) return RedirectToAction("Login");
        ModelState.AddModelError("", "Registration failed");
        return View(user);
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(ECommerceData.Models.User user)
    {
        var result = await _apiService.Login(user);
        if (result != null)
        {
            HttpContext.Session.SetInt32("UserId", result.Id);
            HttpContext.Session.SetString("Username", result.Username);
            return RedirectToAction("PlaceOrder", "Order");
        }
        ModelState.AddModelError("", "Invalid username or password");
        return View(user);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}