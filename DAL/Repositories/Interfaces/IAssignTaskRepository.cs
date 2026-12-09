using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Interfaces
{
    public interface IAssignTaskRepository
    {
        

        IEnumerable<AssignTask> GetAllTasks();

        AssignTask GetTaskById(int id);

        IEnumerable<AssignTask> GetTasksByEmployeeId(int employeeId);

        void AddTask(AssignTask task);

        void UpdateTask(AssignTask task);

    }
}
