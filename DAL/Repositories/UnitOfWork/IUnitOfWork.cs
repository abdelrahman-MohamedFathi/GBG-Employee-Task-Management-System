using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Repositories.Interfaces;

namespace DAL.Repositories.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IEmployeeRepository Employees { get; }
        IManagerRepository Managers { get; }
        IAssignTaskRepository AssignTasks { get; }
        IDepartmentRepository Departments { get; }
        public IActivityLogRepository ActivityLogs { get; }


        int Complete();
    }
}