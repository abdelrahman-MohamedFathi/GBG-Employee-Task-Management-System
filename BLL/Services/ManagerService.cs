using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Helpers;
using BLL.Services.Interfaces;
using DAL.Models;
using DAL.Repositories.Interfaces;
using DAL.Repositories.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
namespace BLL.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LogHelper _logHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ManagerService> _logger;


        public ManagerService(
            IUnitOfWork unitOfWork,
            LogHelper logHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ManagerService> logger)
        {
            _unitOfWork = unitOfWork;
            _logHelper = logHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }
        



        public Employee? GetManagerByUserId(string userId)
        {
            try
            {
                var manager = _unitOfWork.Managers.GetManagerByUserId(userId);
                if (manager == null)
                {
                    _logHelper.Log("Manager", userId, "Read", false, "Manager not found for this User");
                }
                return manager;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Manager", userId, "Read", false, ex.Message);
                _logger.LogError(ex, "Error fetching manager by User ID {UserId}", userId);
                return null;
            }
        }




        public IEnumerable<Employee> GetAllManagers()
        {
            try
            {
                var managers = _unitOfWork.Managers.GetAllManagers();
                _logHelper.Log("Manager", "All", "Read", true);
                return managers;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Manager", "All", "Read", false, ex.Message);
                _logger.LogError(ex, "Error fetching all managers");
                return Enumerable.Empty<Employee>();
            }
        }


        public Employee GetManagerById(int id)
        {
            try {
                var manager = _unitOfWork.Managers.GetManagerById(id);
                if (manager == null)
                {
                    _logHelper.Log($"Manager", id.ToString(), "Read", false, "Manager With ID:{id} not found,");
                }
                return manager;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Manager", id.ToString(), "Read", false, ex.Message);
                _logger.LogError(ex, "Error fetching manager by ID {Id}", id);
                return null;
            }
            
        }

        public Employee? GetManagerByEmployeeId(int id)
        {
            try
            {
                var manager = _unitOfWork.Managers.GetManagerByEmployeeId(id);
                if (manager == null)
                {
                    _logHelper.Log("Manager", id.ToString(), "Read", false, "Manager not found for this employee");
                }
                return manager;
            }
            catch (Exception ex)
            {
                _logHelper.Log("Manager", id.ToString(), "Read", false, ex.Message);
                _logger.LogError(ex, "Error fetching manager for employee ID {Id}", id);
                return null;
            }
        }







        public bool CreateManagerWithUser(Employee manager, UserManager<User> userManager)
        {
            try
            {
                if (manager == null)
                {
                    _logHelper.Log("Manager", "Unknown", "Add", false, "Manager object is null");
                    return false;
                }

                manager.IsManager = true;

                // إنشاء Email وكلمة السر الافتراضية
                string email = $"{manager.FirstName}@Manager.com";
                string password = $"{manager.FirstName}@12345";

                var user = new User
                {
                    UserName = email,
                    Email = email,
                    FirstName = manager.FirstName,
                    LastName = manager.LastName,
                    EmailConfirmed = true
                };

                // إنشاء ال Identity User
                var result = userManager.CreateAsync(user, password).GetAwaiter().GetResult();
                if (!result.Succeeded)
                {
                    _logHelper.Log("Manager", manager.FullName, "Add", false, "Failed to create User");
                    return false;
                }

                userManager.AddToRoleAsync(user, "Manager").GetAwaiter().GetResult();

                // ربط Manager بالـ User
                manager.UserId = user.Id;

                // إضافة Manager للـ Db
                _unitOfWork.Employees.AddEmployee(manager);
                var saveResult = _unitOfWork.Complete();

                if (saveResult > 0)
                {
                    _logHelper.Log("Manager", manager.FullName, "Add", true);
                    return true;
                }
                else
                {
                    _logHelper.Log("Manager", manager.FullName, "Add", false, "No database changes detected while Creating This Manager");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logHelper.Log("Manager", manager.FullName, "Add", false, ex.Message);
                _logger.LogError(ex, "[Manager: {ManagerName}] Add failed by {User}", manager.FullName,
                    _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "Anonymous");
                return false;

            }
        }
    }
}
