using System.Threading.Tasks;
using BLL.Services.Interfaces;
using DAL.Context;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task.Services;

namespace task.Controllers
{
    [Authorize]
    public class AssignTaskController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IManagerService _managerService;
        private readonly IAssignTaskService _assignTaskService;
        private readonly UserManager<User> _userManager;
        private readonly INavigationContextService _navigationContext;

        public AssignTaskController(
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
        [Authorize(Roles = "Admin")]
        public IActionResult Index()
        {
            var tasks = _assignTaskService.GetAllTasks();
            return View(tasks);
        }


        #region CreateEmployeeTask
        [HttpGet]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult CreateEmplyeeTask(int Id, string? returnUrl = null)
        {
            var emp = _employeeService.GetEmployeeById(Id);
            if (emp == null) return NotFound();

            if (!User.IsInRole("Admin"))
            {
                var userId = _userManager.GetUserId(User);
                var currentManager = string.IsNullOrEmpty(userId) ? null : _managerService.GetManagerByUserId(userId);
                if (currentManager == null || emp.ManagerId != currentManager.EmployeeId)
                {
                    return Forbid();
                }
            }

            ViewBag._EmployeeId = Id;
            ViewBag.EmployeeName = emp.FullName;
            ViewBag.ManagerId = emp.ManagerId;
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "AssignTask"));
            return View();
        }

        //-----------------------------------------------------------------------------------------------------

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public IActionResult CreateEmplyeeTask(AssignTask Task)
        {
            ModelState.Remove("Employee");
            if (Task != null && ModelState.IsValid)
            {
                var emp = _employeeService.GetEmployeeById(Task.EmployeeId);
                if (emp == null)
                    return Json(new { success = false, message = "Employee not found." });

                if (!User.IsInRole("Admin"))
                {
                    var userId = _userManager.GetUserId(User);
                    var currentManager = string.IsNullOrEmpty(userId) ? null : _managerService.GetManagerByUserId(userId);
                    if (currentManager == null || emp.ManagerId != currentManager.EmployeeId)
                    {
                        return Forbid();
                    }
                }

                _assignTaskService.AddTask(Task);
                return Json(new { success = true, message = "Task created successfully!" });
            }
            return Json(new { success = false, message = "All fields are required." });
        } 
        #endregion




    }
}
