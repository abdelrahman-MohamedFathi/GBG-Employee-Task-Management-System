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
using task.ViewModels;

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

            var canEditDetails = User.IsInRole("Admin") || User.IsInRole("Manager");
            var fallback = !canEditDetails
                ? Url.Action("MyProfile", "Employee")
                : Url.Action("Tasks", "Employee", new { id = task.EmployeeId });

            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, fallback);
            ViewBag.StatusList = GetTaskStatusList();

            var viewModel = new EditTaskViewModel
            {
                AssignTaskId = task.AssignTaskId,
                EmployeeId = task.EmployeeId,
                Title = task.Title,
                Description = task.Description,
                Status = task.Status,
                CanEditDetails = canEditDetails
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Manager,Employee")]
        public IActionResult EditTask(EditTaskViewModel model, string? returnUrl = null)
        {
            if (model == null)
                return BadRequest();

            var existingTask = _assignTaskService.GetTaskById(model.AssignTaskId);
            if (existingTask == null)
                return LocalRedirect(_navigationContext.ResolveReturnUrl(
                    User, returnUrl, Request.Path, Url.Action("Index", "Employee")));

            if (!CanAccessEmployeeTasks(existingTask.EmployeeId))
                return Forbid();

            var canEditDetails = User.IsInRole("Admin") || User.IsInRole("Manager");

            var fallback = !canEditDetails
                ? Url.Action("MyProfile", "Employee")
                : Url.Action("Tasks", "Employee", new { id = existingTask.EmployeeId });

            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, fallback);

            if (!canEditDetails)
            {
                // Employees can update Status only; ignore any client-submitted Title/Description
                ModelState.Remove(nameof(EditTaskViewModel.Title));
                ModelState.Remove(nameof(EditTaskViewModel.Description));
            }
            else
            {
                if (string.IsNullOrWhiteSpace(model.Title))
                    ModelState.AddModelError(nameof(EditTaskViewModel.Title), "Title is required.");

                if (string.IsNullOrWhiteSpace(model.Description))
                    ModelState.AddModelError(nameof(EditTaskViewModel.Description), "Description is required.");
            }

            if (string.IsNullOrWhiteSpace(model.Status) || !AllowedTaskStatuses.Contains(model.Status))
            {
                ModelState.AddModelError(nameof(EditTaskViewModel.Status), "Please select a valid task status.");
            }

            if (ModelState.IsValid)
            {
                // Build update payload from authoritative existing record to prevent over-posting
                var taskToUpdate = new AssignTask
                {
                    AssignTaskId = existingTask.AssignTaskId,
                    EmployeeId = existingTask.EmployeeId,
                    Title = canEditDetails ? model.Title!.Trim() : existingTask.Title,
                    Description = canEditDetails ? model.Description!.Trim() : existingTask.Description,
                    Status = model.Status
                };

                var result = _assignTaskService.UpdateTask(taskToUpdate);
                if (result)
                    return LocalRedirect(resolvedReturn);

                ModelState.AddModelError("", "Unable to update task. Please try again.");
            }

            model.EmployeeId = existingTask.EmployeeId;
            model.CanEditDetails = canEditDetails;
            if (!canEditDetails)
            {
                model.Title = existingTask.Title;
                model.Description = existingTask.Description;
            }

            ViewBag.ReturnUrl = resolvedReturn;
            ViewBag.StatusList = GetTaskStatusList();

            return View(model);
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

        private static readonly HashSet<string> AllowedTaskStatuses = new(StringComparer.Ordinal)
        {
            "Pending",
            "In Progress",
            "Completed"
        };

        private static List<SelectListItem> GetTaskStatusList() => new()
        {
            new() { Value = "Pending", Text = "Pending" },
            new() { Value = "In Progress", Text = "In Progress" },
            new() { Value = "Completed", Text = "Completed" }
        };
    }
}
