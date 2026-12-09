using System.Threading.Tasks;
using BLL.Services;
using BLL.Services.Interfaces;
using DAL.Context;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using task.Services;

namespace task.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IManagerService _managerService;
        private readonly IAssignTaskService _assignTaskService;
        private readonly UserManager<User> _userManager;
        private readonly INavigationContextService _navigationContext;

        public EmployeeController(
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

        [Authorize(Roles = "Employee")]
        public IActionResult MyProfile(int page = 1)
        {
            var userId = _userManager.GetUserId(User);
            var emp = string.IsNullOrEmpty(userId) ? null : _employeeService.GetEmployeeByUserId(userId);

            if (emp == null)
                return RedirectToAction("Index", "Home");

            int pageSize = 2;
            var totalTasks = emp.AssignedTasks?.Count() ?? 0;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalTasks / pageSize);

            return View(emp);
        }

        #region View_Employees_Data
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Index(int? searchId)
        {
            var employees = _employeeService.GetAllEmployees(searchId);
            return View(employees);
        }
        #endregion

        #region Create_Employee
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag._Departments = new SelectList(_departmentService.GetAllDepartments(), "DepartmentId", "DepartmentName");
            ViewBag._Managers = new SelectList(_managerService.GetAllManagers(), "EmployeeId", "FullName");
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Employee"));

            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Employee emp)
        {
            ModelState.Remove("Department");
            ModelState.Remove("Manager");
            ModelState.Remove("AssignedTasks");

            if (emp == null || !ModelState.IsValid)
                return Json(new { success = false, message = "All Fields Required" });

            var result = _employeeService.CreateEmployeeWithUser(emp, _userManager);

            if (result)
                return Json(new { success = true, message = "Employee Added Successfully", empId = emp.EmployeeId });

            return Json(new { success = false, message = "Image Upload Failed" });
        }
        #endregion

        #region Edit_Employee
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Employee"));

            var emp = _employeeService.GetEmployeeById(id);
            if (emp == null)
                return LocalRedirect(resolvedReturn);

            ViewBag._Departments = new SelectList(
                _departmentService.GetAllDepartments(),
                "DepartmentId",
                "DepartmentName",
                emp.DepartmentId
            );

            ViewBag._Managers = new SelectList(
                _managerService.GetAllManagers(),
                "EmployeeId",
                "FullName",
                emp.ManagerId
            );

            ViewBag.Image = emp.ImagePath;
            ViewBag.ReturnUrl = resolvedReturn;

            return View(emp);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Employee emp, [FromRoute] int id)
        {
            ModelState.Remove("Department");
            ModelState.Remove("Manager");
            ModelState.Remove("AssignedTasks");

            if (emp == null || !ModelState.IsValid)
                return Json(new { success = false, message = "All Fields Required" });

            emp.EmployeeId = id;

            var result = _employeeService.UpdateEmployee(emp);

            if (result)
                return Json(new { success = true, message = "Employee Updated Successfully" });

            return Json(new { success = false, message = "Update Failed" });
        }
        #endregion

        #region View_Department_Of_Employee
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult ViewDepartment(int id, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Employee"));

            var dept = _departmentService.GetDepartmentByEmployeeId(id);
            if (dept == null)
                return LocalRedirect(resolvedReturn);

            ViewBag.ReturnUrl = resolvedReturn;
            return View(dept);
        }
        #endregion

        #region View_Tasks_Of_Employee
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public IActionResult Tasks(int id, string? returnUrl = null)
        {
            if (!CanAccessEmployeeTasks(id))
                return Forbid();

            var tasks = _assignTaskService.GetTasksByEmployeeId(id);
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Employee"));
            return View(tasks);
        }
        #endregion

        #region Edit_Task
        [HttpGet]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public IActionResult EditTask(int id, string? returnUrl = null)
        {
            var task = _assignTaskService.GetTaskById(id);
            if (task == null)
                return LocalRedirect(_navigationContext.ResolveReturnUrl(
                    User, returnUrl, Request.Path, Url.Action("Index", "Employee")));

            if (!CanAccessEmployeeTasks(task.EmployeeId))
                return Forbid();

            var fallback = User.IsInRole("Employee")
                ? Url.Action("MyProfile", "Employee")
                : Url.Action("Tasks", "Employee", new { id = task.EmployeeId });

            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, fallback);
            ViewBag.StatusList = GetTaskStatusList();

            return View(task);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public IActionResult EditTask(AssignTask task, string? returnUrl = null)
        {
            ModelState.Remove("Employee");

            var existingTask = _assignTaskService.GetTaskById(task.AssignTaskId);
            if (existingTask == null)
                return LocalRedirect(_navigationContext.ResolveReturnUrl(
                    User, returnUrl, Request.Path, Url.Action("Index", "Employee")));

            if (!CanAccessEmployeeTasks(existingTask.EmployeeId))
                return Forbid();

            // Prevent tampering with EmployeeId via POST body
            task.EmployeeId = existingTask.EmployeeId;

            var fallback = User.IsInRole("Employee")
                ? Url.Action("MyProfile", "Employee")
                : Url.Action("Tasks", "Employee", new { id = existingTask.EmployeeId });

            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, fallback);

            if (ModelState.IsValid)
            {
                var result = _assignTaskService.UpdateTask(task);
                if (result)
                    return LocalRedirect(resolvedReturn);
            }

            ModelState.AddModelError("", "All Fields Required");
            ViewBag.ReturnUrl = resolvedReturn;
            ViewBag.StatusList = GetTaskStatusList();

            return View(task);
        }
        #endregion

        #region Delete_Employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Employee"));

            var emp = _employeeService.GetEmployeeById(id);
            if (emp == null)
                return LocalRedirect(resolvedReturn);

            _employeeService.DeleteEmployee(emp);
            return LocalRedirect(resolvedReturn);
        }
        #endregion

        private bool CanAccessEmployeeTasks(int targetEmployeeId)
        {
            if (User.IsInRole("Admin"))
                return true;

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return false;

            if (User.IsInRole("Manager"))
            {
                var currentManager = _managerService.GetManagerByUserId(userId);
                var targetEmployee = _employeeService.GetEmployeeById(targetEmployeeId);
                return currentManager != null &&
                       targetEmployee != null &&
                       targetEmployee.ManagerId == currentManager.EmployeeId;
            }

            if (User.IsInRole("Employee"))
            {
                var targetEmployee = _employeeService.GetEmployeeById(targetEmployeeId);
                return targetEmployee != null && string.Equals(targetEmployee.UserId, userId, StringComparison.Ordinal);
            }

            return false;
        }

        private static List<SelectListItem> GetTaskStatusList() => new()
        {
            new() { Value = "Pending", Text = "Pending" },
            new() { Value = "In Progress", Text = "In Progress" },
            new() { Value = "Completed", Text = "Completed" }
        };
    }
}
