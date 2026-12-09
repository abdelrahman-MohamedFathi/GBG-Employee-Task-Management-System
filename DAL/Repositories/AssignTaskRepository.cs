using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using DAL.Context;

namespace DAL.Repositories
{
    public class AssignTaskRepository : IAssignTaskRepository
    {
        private readonly websiteContext _context;

        public AssignTaskRepository(websiteContext context)
        {
            _context = context;
        }



        public IEnumerable<AssignTask> GetAllTasks()
        {
            return _context.AssignTasks.Include(e=>e.Employee)
                .AsEnumerable();
        }

        public AssignTask GetTaskById(int id)
        {
            return _context.AssignTasks.AsNoTracking().FirstOrDefault(t => t.AssignTaskId == id);
        }

        public IEnumerable<AssignTask> GetTasksByEmployeeId(int employeeId)
        {
            return _context.AssignTasks.Include(t => t.Employee).AsNoTracking()
                .Where(t => t.EmployeeId == employeeId)
                .AsEnumerable();
        }



        public void AddTask(AssignTask task)
        {
            _context.AssignTasks.Add(task);
        }


        public void UpdateTask(AssignTask task)
        {
            _context.AssignTasks.Update(task);
        }

        public void DeleteTask(int id)
        {
            var task = _context.AssignTasks.Find(id);
            if (task != null)
            {
                _context.AssignTasks.Remove(task);
            }

        }


    }
}