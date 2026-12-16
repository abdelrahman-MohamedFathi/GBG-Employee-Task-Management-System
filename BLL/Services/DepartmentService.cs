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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BLL.Services
{

    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LogHelper _logHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<DepartmentService> _logger;


        public DepartmentService(
            IUnitOfWork unitOfWork,
            LogHelper logHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<DepartmentService> logger)
        {
            _unitOfWork = unitOfWork;
            _logHelper = logHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public IEnumerable<Department> GetAllDepartments()
        {
            try
            {
                return _unitOfWork.Departments.GetAllDepartments();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all departments");
                _logHelper.Log("Department", "System", "Read", false, ex.Message);
                return Enumerable.Empty<Department>();
            }
        }







        public Department? GetDepartmentById(int id)
        {
            try
            {
                return _unitOfWork.Departments.GetDepartmentById(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department by id {DepartmentId}", id);
                _logHelper.Log("Department", id.ToString(), "GetById", false, ex.Message);
                return null;
            }
        }




















        public Department? GetDepartmentByEmployeeId(int id)
        {
            try
            {
                return _unitOfWork.Departments.GetDepartmentByEmployeeId(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving department for employee {EmployeeId}", id);
                _logHelper.Log("Department", id.ToString(), "GetByEmployeeId", false, ex.Message);
                return null;
            }
        }






















        public bool CreateDepartment(Department department)
        {
            if (department == null)
            {
                _logHelper.Log("Department", "Unknown", "Add", false, "Department object is null");
                return false;
            }

            try
            {
                _unitOfWork.Departments.AddDepartment(department);
                var result = _unitOfWork.Complete();

                if (result > 0)
                {
                    _logHelper.Log("Department", department.DepartmentName, "Add", true);
                    return true;
                }

                _logHelper.Log("Department", department.DepartmentName, "Add", false, "No database changes were detected while Creating The Department");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating department: {DepartmentName}", department.DepartmentName);
                _logHelper.Log("Department", department.DepartmentName, "Add", false, ex.Message.ToString());
                return false;
            }
        }
























        // Update
        public bool UpdateDepartment(Department department)
        {
            if (department == null)
            {
                _logHelper.Log("Department", "Unknown", "Update", false, "Department object is null");
                return false;
            }

            try
            {
                _unitOfWork.Departments.UpdateDepartment(department);
                var result = _unitOfWork.Complete();

                if (result > 0)
                {
                    _logHelper.Log("Department", department.DepartmentName, "Update", true, "Department updated successfully");
                    return true;
                }

                _logHelper.Log("Department", department.DepartmentName, "Update", false, "No database changes were detected while Updating The Department");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating department: {DepartmentName}", department.DepartmentName);
                _logHelper.Log("Department", department.DepartmentName, "Update", false, ex.Message);
                return false;
            }
        }

        public bool HasEmployees(int departmentId)
        {
            try
            {
                return _unitOfWork.Departments.HasEmployees(departmentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking employees for department {DepartmentId}", departmentId);
                _logHelper.Log("Department", departmentId.ToString(), "Read", false, ex.Message);
                // Fail safe: prevent deletion if employee existence cannot be verified
                return true;
            }
        }

        // Delete
        public bool DeleteDepartment(int departmentId)
        {
            var department = _unitOfWork.Departments.GetDepartmentById(departmentId);

            if (department == null)
            {
                _logHelper.Log("Department", "Unknown", "Delete", false, $"Department with ID {departmentId} not found");
                _logger.LogWarning("Attempted to delete non-existent department with ID {DepartmentId}", departmentId);
                return false;
            }

            if (_unitOfWork.Departments.HasEmployees(departmentId))
            {
                _logHelper.Log("Department", department.DepartmentName, "Delete", false, "Cannot delete department with assigned employees");
                _logger.LogWarning("Blocked deletion of department {DepartmentId} ({DepartmentName}) because it has assigned employees", departmentId, department.DepartmentName);
                return false;
            }

            try
            {
                _unitOfWork.Departments.DeleteDepartment(department);
                var result = _unitOfWork.Complete();

                if (result > 0)
                {
                    _logHelper.Log("Department", department.DepartmentName, "Delete", true, "Department deleted successfully");
                    return true;
                }

                _logHelper.Log("Department", department.DepartmentName, "Delete", false, "No database changes were detected while deleting The Department");
                return false;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogWarning(ex, "Database constraint prevented deleting department {DepartmentId} ({DepartmentName})", departmentId, department.DepartmentName);
                _logHelper.Log("Department", department.DepartmentName, "Delete", false, "Deletion blocked by database referential integrity constraint");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting department: {DepartmentName}", department.DepartmentName);
                _logHelper.Log("Department", department.DepartmentName, "Delete", false, ex.ToString());
                return false;
            }
        }
    }
}





