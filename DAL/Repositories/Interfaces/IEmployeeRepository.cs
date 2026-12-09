using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;


namespace DAL.Repositories.Interfaces
{
    public interface IEmployeeRepository
    {

        Employee GetEmployeeByUserId(string userId);

        IEnumerable<Employee> GetAllEmployees();

        IEnumerable<Employee> GetEmployeesByManagerId(int managerId);

        Employee GetEmployeeById(int employeeId);
        void AddEmployee(Employee employee);
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(Employee employee);

    }
}
