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
    public class ManagerRepository : IManagerRepository
    {
        private readonly websiteContext _context;

        public ManagerRepository(websiteContext context)
        {
            _context = context;
        }

        public Employee? GetManagerByUserId(string userId)
        {
            return _context.Employees
                .Include(e => e.Employees)
                .ThenInclude(e => e.AssignedTasks)
                .Include(e => e.Department)
                .Include(e => e.Manager)
                .Include(e => e.User)
                .AsNoTracking()
                .FirstOrDefault(e => e.UserId == userId && e.IsManager == true);
        }


        public IEnumerable<Employee> GetAllManagers()
        {
            return _context.Employees
                .Include(e => e.Employees)
                .Where(e => e.IsManager == true)
                .AsEnumerable();
        }

        public Employee? GetManagerById(int id)
        {
            return _context.Employees
                .Include(e => e.Employees).AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == id && e.IsManager == true);
        }

        public Employee? GetManagerByEmployeeId(int id)
        {
            var employee = _context.Employees.AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == id);
            if (employee == null || employee.ManagerId == null)
                return null;
            return _context.Employees
                .Include(e => e.Employees)
                .FirstOrDefault(m => m.EmployeeId == employee.ManagerId && m.IsManager == true);
        }

        

        public void AddManager(Employee manager)
        {
            _context.Employees.Add(manager);
        }

        //public void DeleteManager(int ManagerId)
        //{
        //    var manager = _context.Employees.FirstOrDefault(e => e.ManagerId == ManagerId && e.IsManager==true);
        //    _context.Employees.Remove(manager);
        //}


    }
}