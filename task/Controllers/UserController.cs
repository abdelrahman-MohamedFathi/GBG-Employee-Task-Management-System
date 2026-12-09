using System;
using DAL.Context;
using DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task.Services;

namespace task.Controllers
{
    public class UserController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly websiteContext _context;
        private readonly INavigationContextService _navigationContext;


        public UserController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            websiteContext context,
            INavigationContextService navigationContext)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _navigationContext = navigationContext;
        }



        // GET: Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string _Email, string _Password, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (string.IsNullOrEmpty(_Email) || string.IsNullOrEmpty(_Password))
            {
                ViewBag.Error = "Email and password are required";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(_Email);
            if (user == null)
            {
                ViewBag.Error = "User not found";
                return View();
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, _Password, false);
            if (!result.Succeeded)
            {
                ViewBag.Error = "Invalid password";
                return View();
            }

            await _signInManager.SignInAsync(user, false);
            var principal = await _signInManager.CreateUserPrincipalAsync(user);
            if (_navigationContext.IsValidReturnUrlForUser(principal, returnUrl))
            {
                return LocalRedirect(returnUrl!.Trim());
            }

            return RedirectToAction("Index", "Home");
        }



        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string FirstName, string LastName, string Email, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Passwords do not match";
                return View();
            }

            var user = new User
            {
                UserName = Email,
                Email = Email,
                FirstName = FirstName,
                LastName = LastName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                // تحديد Role و إنشاء Employee/Manager بناءً على Email
                if (Email.Contains("@Employee"))
                {
                    await _userManager.AddToRoleAsync(user, "Employee");

                    // إنشاء Employee entity مرتبط بالـ User
                    var employee = new Employee
                    {
                        FirstName = FirstName,
                        LastName = LastName,
                        UserId = user.Id,
                        IsManager = false
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, false);
                    return RedirectToAction("MyProfile", "Employee");
                }
                else if (Email.Contains("@Manager"))
                {
                    await _userManager.AddToRoleAsync(user, "Manager");

                    // إنشاء Manager entity مرتبط بالـ User
                    var manager = new Employee
                    {
                        FirstName = FirstName,
                        LastName = LastName,
                        UserId = user.Id,
                        IsManager = true
                    };

                    _context.Employees.Add(manager);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, false);
                    return RedirectToAction("MyProfile", "Manager");
                }
                else
                {
                    // لو مش مطابق لأي Role
                    ViewBag.Error = "Invalid email format. Use @Employee or @Manager";
                    return View();
                }
            }

            foreach (var error in result.Errors)
            {
                ViewBag.Error = error.Description;
            }

            return View();
        }



        // Logout
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "User");
        }
    }
}
