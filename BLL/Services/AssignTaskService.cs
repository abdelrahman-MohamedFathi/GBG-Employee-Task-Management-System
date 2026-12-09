using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.Helpers;
using BLL.Services.Interfaces;
using DAL.Models;
using DAL.Repositories.UnitOfWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BLL.Services
{
    public class AssignTaskService : IAssignTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly LogHelper _logHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<AssignTaskService> _logger;


        public AssignTaskService(
            IUnitOfWork unitOfWork,
            LogHelper logHelper,
            IHttpContextAccessor httpContextAccessor,
            ILogger<AssignTaskService> logger)
        {
            _unitOfWork = unitOfWork;
            _logHelper = logHelper;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }


        public IEnumerable<AssignTask> GetAllTasks()
        {
            try
            {
                return _unitOfWork.AssignTasks.GetAllTasks();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all tasks");
                _logHelper.Log("AssignTask", "System", "GetAll", false, ex.Message);
                return Enumerable.Empty<AssignTask>();
            }
        }

        public IEnumerable<AssignTask> GetTasksByEmployeeId(int employeeId)
        {
            return _unitOfWork.AssignTasks.GetTasksByEmployeeId(employeeId);
        }

        public AssignTask GetTaskById(int id)
        {
            return _unitOfWork.AssignTasks.GetTaskById(id);
        }


// Add new task
        public bool AddTask(AssignTask task)
        {
            if (task == null)
            {
                _logHelper.Log("AssignTask", "Unknown", "Add", false, "Task object is null");
                return false;
            }

            try
            {
                _unitOfWork.AssignTasks.AddTask(task);
                var result = _unitOfWork.Complete();

                if (result > 0)
                {
                    _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Add", true, "Task added successfully");
                    return true;
                }

                _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Add", false, "No database changes were detected while Creating The Task");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding task: {TaskTitle}", task.Title);
                _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Add", false, ex.ToString());
                return false;
            }
        }

        // Update task
        public bool UpdateTask(AssignTask task)
        {
            if (task == null)
            {
                _logHelper.Log("AssignTask", "Unknown", "Update", false, "Task object is null");
                return false;
            }

            try
            {
                _unitOfWork.AssignTasks.UpdateTask(task);
                var result = _unitOfWork.Complete();

                if (result > 0)
                {
                    _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Update", true);
                    return true;
                }

                _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Update", false, "No database changes were detected while updating The Task");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString(), "Error while updating task: {TaskTitle}", task.Title);
                _logHelper.Log("AssignTask", task.Title ?? "Unnamed Task", "Update", false, ex.ToString());
                return false;
            }
        }


    }
}
