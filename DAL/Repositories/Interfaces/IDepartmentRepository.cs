using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories.Interfaces
{
    public interface IDepartmentRepository
    {

        IEnumerable<Department> GetAllDepartments();

        Department GetDepartmentById(int id);

        Department GetDepartmentByEmployeeId(int id);

        bool HasEmployees(int departmentId);

        void AddDepartment(Department department);

        void UpdateDepartment(Department department);

        void DeleteDepartment(Department department);

    }
}
