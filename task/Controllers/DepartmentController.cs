using BLL.Services.Interfaces;
using DAL.Context;
using DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using task.Services;

namespace task.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService _departmentService;
        private readonly INavigationContextService _navigationContext;

        public DepartmentController(IDepartmentService departmentService, INavigationContextService navigationContext)
        {
            _departmentService = departmentService;
            _navigationContext = navigationContext;
        }


        #region View_departments

        [HttpGet]
        public IActionResult Index(int? searchId)
        {
            var departments = _departmentService.GetAllDepartments();
            if (searchId.HasValue)
            {
                departments = departments.Where(e => e.DepartmentId == searchId);
            }
            return View(departments);
        }

        #endregion

        //---------------------------------------------------------------------------------------------------

        #region Edit_Department
        [HttpGet]
        public IActionResult Edit(int Id, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Department"));

            var dept = _departmentService.GetDepartmentById(Id);
            if (dept == null)
                return LocalRedirect(resolvedReturn);

            ViewBag.ReturnUrl = resolvedReturn;
            return View(dept);
        }
        //-----------------------------------------------
        [HttpPost]
        public IActionResult Edit(Department dept, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Department"));

            if (ModelState.IsValid)
            {
                _departmentService.UpdateDepartment(dept);
                return LocalRedirect(resolvedReturn);
            }
            ModelState.AddModelError("", "All Fields Required");
            ViewBag.ReturnUrl = resolvedReturn;
            return View(dept);
        }
        #endregion

        //---------------------------------------------------------------------------------------------------

        #region Create_Department

        [HttpGet]
        public IActionResult Create(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Department"));
            return View();
        }
        //-----------------------------------------------

        [HttpPost]
        public IActionResult Create(Department dept)
        {
            if (dept != null && ModelState.IsValid)
            {
                var success = _departmentService.CreateDepartment(dept);
                return Json(new { success = true, message = "Department Created Successfully", id = dept.DepartmentId });
            }

            return Json(new { success = false, message = "All Fields Required" });
        }

        #endregion

        //---------------------------------------------------------------------------------------------------

        #region Delete_Department

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, string? returnUrl = null)
        {
            var resolvedReturn = _navigationContext.ResolveReturnUrl(
                User, returnUrl, Request.Path, Url.Action("Index", "Department"));

            var dept = _departmentService.GetDepartmentById(id);
            if (dept == null)
                return NotFound();

            if (_departmentService.HasEmployees(id))
            {
                TempData["ErrorMessage"] = "You can't delete a department that has employees.";
                return LocalRedirect(resolvedReturn);
            }

            var deleted = _departmentService.DeleteDepartment(dept.DepartmentId);
            if (!deleted)
            {
                TempData["ErrorMessage"] = "You can't delete a department that has employees.";
                return LocalRedirect(resolvedReturn);
            }

            TempData["SuccessMessage"] = "Department deleted successfully!";
            return LocalRedirect(resolvedReturn);
        }


        #endregion


    }
}
