using BLL.Services.Interfaces;
using DAL.Context;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using task.Services;

namespace task.Controllers
{
    [Authorize]
    public class ManagerController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IManagerService _managerService;
        private readonly IAssignTaskService _assignTaskService;
        private readonly UserManager<User> _userManager;
        private readonly INavigationContextService _navigationContext;

        public ManagerController(
            IEmployeeService employeeService,
            IManagerService managerService,
            IDepartmentService departmentService,
            IAssignTaskService assignTaskService,
            UserManager<User> userManager,
            INavigationContextService navigationContext)
        {
            _employeeService = employeeService;
            _departmentService = departmentService;
            _managerService = managerService;
            _assignTaskService = assignTaskService;
            _userManager = userManager;
            _navigationContext = navigationContext;
        }

        [HttpGet]
        [Authorize(Roles = "Manager")]
        public IActionResult MyProfile()
        {
            var userId = _userManager.GetUserId(User);
            var manager = string.IsNullOrEmpty(userId) ? null : _managerService.GetManagerByUserId(userId);

            if (manager == null)
                return RedirectToAction("Index", "Home");

            return View(manager);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var mangers = _managerService.GetAllManagers();
            return View(mangers);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ViewEmployees(int id, string? returnUrl = null)
        {
            var employees = _employeeService.GetEmployeesUnderManager(id);
            ViewBag.ManagerId = id;
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Manager"));
            return View(employees);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag._Departments = new SelectList(_departmentService.GetAllDepartments(), "DepartmentId", "DepartmentName");
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Manager"));
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Employee manager)
        {
            ModelState.Remove("Department");

            if (ModelState.IsValid)
            {
                var result = _managerService.CreateManagerWithUser(manager, _userManager);

                if (result)
                {
                    return Json(new { success = true, message = "✅ Manager created successfully!" });
                }

                return Json(new { success = false, message = "❌ Failed to add manager." });
            }

            return Json(new { success = false, message = "⚠️ Invalid form data." });
        }




    }
}
