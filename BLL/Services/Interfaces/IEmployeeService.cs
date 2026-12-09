using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services.Interfaces
{
    public interface IEmployeeService
    {
        Employee GetEmployeeByUserId(string userId);

        IEnumerable<Employee> GetAllEmployees(int? searchId);

        IEnumerable<Employee> GetEmployeesUnderManager(int managerId);

        Employee? GetEmployeeById(int id);
        bool CreateEmployeeWithUser(Employee emp, UserManager<User> userManager);
        bool UpdateEmployee(Employee emp);

        bool DeleteEmployee(Employee emp);
    }
}
