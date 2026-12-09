using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using DAL.Context;

namespace DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly websiteContext _context;

        public EmployeeRepository(websiteContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Employees)
                .Include(e => e.AssignedTasks)
                .Include(e => e.Manager)
                .Where(e => e.IsManager == false)
                .AsEnumerable();
        }



        public IEnumerable<Employee> GetEmployeesByManagerId(int managerId)
        {
            return _context.Employees.AsNoTracking().Where(e => e.ManagerId == managerId).ToList();
        }


        public Employee GetEmployeeById(int employeeId)
        {
            return _context.Employees.AsNoTracking().FirstOrDefault(e => e.EmployeeId == employeeId);
        }





        public Employee GetEmployeeByUserId(string userId)
        {
            return _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Manager)
                .Include(e => e.AssignedTasks)
                .Include(e => e.User)
                .FirstOrDefault(e => e.UserId == userId);
        }




        public void AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
        }

        public void UpdateEmployee(Employee employee)
        {
            _context.Employees.Update(employee);
        }

        public void DeleteEmployee(Employee employee)
        {
            _context.Employees.Remove(employee);
        }

    }
}
