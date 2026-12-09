using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace BLL.Services.Interfaces
{
    public interface IAssignTaskService
    {

        IEnumerable<AssignTask> GetAllTasks();
        IEnumerable<AssignTask> GetTasksByEmployeeId(int employeeId);

        AssignTask GetTaskById(int id);
        bool AddTask(AssignTask task);

        bool UpdateTask(AssignTask task);

      







    }
}
