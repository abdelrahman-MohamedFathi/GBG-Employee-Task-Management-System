using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Helpers;
using BLL.Services.Interfaces;
using DAL.Models;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using DAL.Repositories.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Logging;
using FileHelper = BLL.Helpers.FileHelper;
using LogHelper = BLL.Helpers.LogHelper;

namespace BLL.Services
{
    public class EmployeeService : IEmployeeService 
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LogHelper _logHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<EmployeeService> _logger ;
        private readonly FileHelper _fileHelper;


        public EmployeeService(
            IUnitOfWork unitOfWork,
            LogHelper logHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<EmployeeService> logger,
            FileHelper fileHelper)
        {
            _unitOfWork = unitOfWork;
            _logHelper = logHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
            _fileHelper = fileHelper;
        }





        public Employee GetEmployeeByUserId(string userId)
        {
            return _unitOfWork.Employees.GetEmployeeByUserId(userId);
        }



        public IEnumerable<Employee> GetAllEmployees(int? searchId)
        {
            try
            {
                var employees = _unitOfWork.Employees.GetAllEmployees();

                if (searchId.HasValue){ employees = employees.Where(e => e.EmployeeId == searchId); }
                return employees;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all employees");
                _logHelper.Log("Employee", "System", "Read", false, ex.Message);
                return Enumerable.Empty<Employee>();
            }
        }


        public Employee? GetEmployeeById(int id)
        {
            try
            {
                var employee = _unitOfWork.Employees.GetEmployeeById(id);
                if (employee == null)
                    _logHelper.Log("Employee", id.ToString(), "Read", false, "Employee not found");

                return employee;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Employee", id.ToString(), "Read", false, ex.Message);
                _logger.LogError(ex, "Error retrieving employee with ID {Id}", id);
                return null;
            }
        }







        public IEnumerable<Employee> GetEmployeesUnderManager(int managerId)
        {
            try
            {
                var employees = _unitOfWork.Employees.GetEmployeesByManagerId(managerId);
                return employees;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Employee", managerId.ToString(), "Read", false, ex.Message);
                _logger.LogError(ex, "Error retrieving employees under manager ID {Id}", managerId);
                return Enumerable.Empty<Employee>();
            }
        }


        



        public bool CreateEmployeeWithUser(Employee emp, UserManager<User> userManager)
        {
            try
            {
                if (emp == null)
                {
                    _logHelper.Log("Employee", "Unknown", "Add", false, "Employee object is null");
                    return false;
                }

                if (emp.ImageFile != null)
                {
                    var imageName = _fileHelper.UploadImage(emp.ImageFile);
                    if (imageName != null)
                        emp.ImagePath = Path.Combine("Files", "Images", imageName);
                }
                emp.IsManager = false;

                string email = $"{emp.FirstName}@Employee.com";
                string password = $"{emp.FirstName}@12345";

                var user = new User
                {
                    UserName = email,
                    Email = email,
                    FirstName = emp.FirstName,
                    LastName = emp.LastName,
                    EmailConfirmed = true
                };

                var result = userManager.CreateAsync(user, password).GetAwaiter().GetResult();
                if (!result.Succeeded)
                {
                    _logHelper.Log("Employee", emp.FullName, "Add", false, "Failed to create User");
                    return false;
                }

                userManager.AddToRoleAsync(user, "Employee").GetAwaiter().GetResult();

                emp.UserId = user.Id;

                _unitOfWork.Employees.AddEmployee(emp);
                var saveResult = _unitOfWork.Complete();

                if (saveResult > 0)
                {
                    _logHelper.Log("Employee", emp.FullName, "Add", true);
                    return true;
                }
                else
                {
                    _logHelper.Log("Employee", emp.FullName, "Add", false, "No database changes detected while Creating This Employee");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logHelper.Log("Employee", emp.FullName, "Add", false, ex.Message);
                _logger.LogError(ex, "[Employee: {EmployeeName}] Add failed by {User}", emp.FullName,
                    _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Anonymous");
                return false;
            }
        }








        public bool UpdateEmployee(Employee emp)
        {
            try
            {
                if (emp == null) return false;
                var existingEmployee = _unitOfWork.Employees.GetEmployeeById(emp.EmployeeId);
                if (existingEmployee == null) return false;

                if (emp.ImageFile != null)
                {
                    var imageName = _fileHelper.UploadImage(emp.ImageFile);
                    if (imageName != null)
                        emp.ImagePath = Path.Combine("Files", "Images", imageName);
                }
                else
                {
                    emp.ImagePath = existingEmployee.ImagePath;
                }

                emp.UserId = existingEmployee.UserId;
                emp.IsManager = existingEmployee.IsManager;

                _unitOfWork.Employees.UpdateEmployee(emp);
                var result = _unitOfWork.Complete();


                if (result > 0)
                {
                    _logHelper.Log("Employee", emp.FullName, "Update", true);
                    return true;
                }
                _logHelper.Log("Employee", emp.FullName, "Update", false, "No database changes were detected while Updating This Employee");
                return false;



            }
            catch (Exception ex){
                _logHelper.Log("Employee", emp.FullName, "Update", false, ex.Message);
                _logger.LogError(ex, "[Employee: {EmployeeName}] Update failed by {User}", emp.FullName, _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Anonymous");
                return false;
            }
        }






        public bool DeleteEmployee(Employee emp)
        {
            try
            {
                var existingEmployee = _unitOfWork.Employees.GetEmployeeById(emp.EmployeeId);
                if (existingEmployee == null) return false;

                _unitOfWork.Employees.DeleteEmployee(existingEmployee);
                var result = _unitOfWork.Complete();
                if (result > 0)
                {
                    _logHelper.Log("Employee", emp.FullName, "Delete", true);
                    return true;
                }
                _logHelper.Log("Employee", emp.FullName, "Delete", false, "No database changes were detected while Deleting This Employee");
                return false;
            }

            catch (Exception ex)
            {
                _logHelper.Log("Employee", emp.FullName, "Delete", false, ex.Message);
                _logger.LogError(ex, "[Employee: {EmployeeName}] Delete failed by {User}", emp.FullName, _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Anonymous");
                return false;
            }
        }

    }










}

