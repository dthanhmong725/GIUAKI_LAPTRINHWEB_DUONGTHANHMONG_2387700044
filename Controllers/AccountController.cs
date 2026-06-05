using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Models;

namespace BUOI7_KIEMTRAGIUAKI_DuongThanhMong_2387700044.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(UserManager<ApplicationUser> userManager,
                             SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ── REGISTER ─────────────────────────────────────────
    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string username, string email, string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            ModelState.AddModelError("", "Mật khẩu xác nhận không khớp");
            return View();
        }

        var user = new ApplicationUser { UserName = username, Email = email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Student");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError("", error.Description);

        return View();
    }

    // ── LOGIN ─────────────────────────────────────────────
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewBag.ReturnUrl = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password,
                                           bool rememberMe, string? returnUrl = null)
    {
        var result = await _signInManager.PasswordSignInAsync(username, password, rememberMe, false);

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? "/Home");

        ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
        return View();
    }

    // ── LOGOUT ───────────────────────────────────────────
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    // ── GOOGLE OAuth ──────────────────────────────────────
    [HttpGet]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { returnUrl });
        var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
        return Challenge(properties, provider);
    }

    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
    {
        var info = await _signInManager.GetExternalLoginInfoAsync();
        if (info == null) return RedirectToAction("Login");

        var result = await _signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey, isPersistent: false);

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? "/Home");

        // Chưa có tài khoản → tạo mới
        var email = info.Principal.FindFirstValue(ClaimTypes.Email) ?? "";
        var userName = email.Contains("@") ? email.Split('@')[0] : "user";

        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user);
        if (createResult.Succeeded)
        {
            await _userManager.AddLoginAsync(user, info);
            await _userManager.AddToRoleAsync(user, "Student");
            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl ?? "/Home");
        }

        ModelState.AddModelError("", "Không thể tạo tài khoản từ Google. Email có thể đã được dùng.");
        return RedirectToAction("Login");
    }

    // ── ACCESS DENIED ─────────────────────────────────────
    public IActionResult AccessDenied() => View();
}
