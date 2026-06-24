using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Streamer.Data.Context;
using Streamer.Services.DTOs;
using Streamer.Services.Interfaces;
using Streamer.Web.Models;

namespace Streamer.Web.Controllers;

public class AccountController : Controller
{
    private readonly IAccountService _accountService;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(IAccountService accountService, SignInManager<ApplicationUser> signInManager)
    {
        _accountService = accountService;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _accountService.RegisterAsync(new RegisterDto
        {
            FullName = model.FullName,
            Email = model.Email,
            Password = model.Password
        });

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        HttpContext.Session.SetString("JwtToken", result.Token);
        HttpContext.Session.SetString("UserName", result.FullName);
        HttpContext.Session.SetString("UserId", result.UserId);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _accountService.LoginAsync(new LoginDto
        {
            Email = model.Email,
            Password = model.Password
        });

        if (!result.Success)
        {
            ModelState.AddModelError("", result.Message);
            return View(model);
        }

        HttpContext.Session.SetString("JwtToken", result.Token);
        HttpContext.Session.SetString("UserName", result.FullName);
        HttpContext.Session.SetString("UserId", result.UserId);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
