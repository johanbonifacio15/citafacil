using CitaFacil.Models;
using CitaFacil.Services;
using CitaFacil.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CitaFacil.Controllers;

public class SettingsController : Controller
{
    private readonly IBusinessSettingsService _settings;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public SettingsController(
        IBusinessSettingsService settings,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
    {
        _settings = settings;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // GET: /Settings
    public async Task<IActionResult> Index()
    {
        var settings = await _settings.GetAsync();
        return View(settings);
    }

    // POST: /Settings
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        [Bind("BusinessName,OpenTime,CloseTime")] BusinessSettings model)
    {
        if (model.CloseTime <= model.OpenTime)
        {
            ModelState.AddModelError(
                nameof(model.CloseTime),
                "La hora de cierre debe ser posterior a la de apertura.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await _settings.UpdateAsync(model.BusinessName, model.OpenTime, model.CloseTime);

        TempData["Success"] = "Configuración guardada.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Settings/Password
    [HttpGet]
    public IActionResult Password()
    {
        return View(new ChangePasswordViewModel());
    }

    // POST: /Settings/Password
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Password(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var result = await _userManager.ChangePasswordAsync(
            user, model.CurrentPassword, model.NewPassword);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        await _signInManager.RefreshSignInAsync(user);

        TempData["Success"] = "Contraseña actualizada.";
        return RedirectToAction(nameof(Password));
    }
}