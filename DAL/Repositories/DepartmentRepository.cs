using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Context;
using DAL.Models;
using DAL.Repositories;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using DAL.Context;

namespace DAL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly websiteContext _context;

        public DepartmentRepository(websiteContext context)
        {
            _context = context;
        }



        public IEnumerable<Department> GetAllDepartments()
        {
            return _context.Departments.Include(e => e.Employees).AsEnumerable();
        }

        public Department? GetDepartmentById(int departmentId)
        {
            return _context.Departments.AsNoTracking().FirstOrDefault(d => d.DepartmentId == departmentId);
        }


        public Department? GetDepartmentByEmployeeId(int employeeId)
        {
            var employee = _context.Employees.Include(e => e.Department).AsNoTracking()
                .FirstOrDefault(e => e.EmployeeId == employeeId);
            return employee?.Department;
        }

        public bool HasEmployees(int departmentId)
        {
            return _context.Employees.Any(e => e.DepartmentId == departmentId);
        }



        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
        }


        public void UpdateDepartment(Department department)
        {
            _context.Departments.Update(department);
        }


        public void DeleteDepartment(Department department)
        {
            _context.Departments.Remove(department);
        }




    }
}
