using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.AspNetCore.Identity;

namespace BLL.Services.Interfaces
{
    public interface IManagerService
    {

        public Employee? GetManagerByUserId(string userId);

        IEnumerable<Employee> GetAllManagers();

        Employee? GetManagerById(int id);
        Employee GetManagerByEmployeeId(int employeeId);
        bool CreateManagerWithUser(Employee manager, UserManager<User> userManager);

        //bool DeleteManger(Employee manager);

    }
}
