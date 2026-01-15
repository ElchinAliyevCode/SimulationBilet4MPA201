using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SimulationBilet4MPA201.Models;
using SimulationBilet4MPA201.ViewModels.AccountViewModels;

namespace SimulationBilet4MPA201.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManeger;
    private readonly SignInManager<AppUser> _signUser;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountController(UserManager<AppUser> userManeger, SignInManager<AppUser> signUser, RoleManager<IdentityRole> roleManager)
    {
        _userManeger = userManeger;
        _signUser = signUser;
        _roleManager = roleManager;
    }

    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var existEmail = await _userManeger.FindByEmailAsync(vm.Email);
        if (existEmail != null)
        {
            ModelState.AddModelError("", "Email is already exist");
            return View(vm);
        }

        var existUsername = await _userManeger.FindByNameAsync(vm.UserName);
        if (existUsername != null)
        {
            ModelState.AddModelError("", "Username is already exist");
            return View(vm);
        }

        AppUser user = new AppUser()
        {
            Email = vm.Email,
            UserName = vm.UserName
        };

        var result = await _userManeger.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            return BadRequest();
        }

        result = await _userManeger.AddToRoleAsync(user, "Member");
        if (!result.Succeeded)
        {
            await _userManeger.DeleteAsync(user);
            return BadRequest();
        }

        return RedirectToAction(nameof(Login));

    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var user = await _userManeger.FindByEmailAsync(vm.Email);
        if (user == null)
        {
            return NotFound();
        }

        var result = await _userManeger.CheckPasswordAsync(user, vm.Password);
        if (!result)
        {
            ModelState.AddModelError("", "Email or password is wrong!");
            return View(vm);
        }

        await _signUser.SignInAsync(user, false);

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await _signUser.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> CreateRoles()
    {
        var adminRole = new IdentityRole()
        {
            Name = "Admin"
        };

        var memberRole = new IdentityRole()
        {
            Name = "Member"
        };

        var result = await _roleManager.CreateAsync(adminRole);
        if (!result.Succeeded)
        {
            return BadRequest();
        }

        result = await _roleManager.CreateAsync(memberRole);
        if (!result.Succeeded)
        {
            return BadRequest();
        }

        return Ok("Created");
    }
}
