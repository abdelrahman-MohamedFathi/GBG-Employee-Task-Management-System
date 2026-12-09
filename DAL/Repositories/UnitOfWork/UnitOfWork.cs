using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Context;
using DAL.Models;
using DAL.Repositories.Interfaces;
namespace DAL.Repositories.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly websiteContext _context;

        public IEmployeeRepository Employees { get; private set; }
        public IManagerRepository Managers { get; private set; }
        public IAssignTaskRepository AssignTasks { get; private set; }
        public IDepartmentRepository Departments { get; private set; }
        public IActivityLogRepository ActivityLogs { get; private set; }


        public UnitOfWork(websiteContext context)
        {
            _context = context;
            Employees = new EmployeeRepository(_context);
            Managers = new ManagerRepository(_context);
            AssignTasks = new AssignTaskRepository(_context);
            Departments = new DepartmentRepository(_context);
            ActivityLogs = new ActivityLogRepository(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
    }