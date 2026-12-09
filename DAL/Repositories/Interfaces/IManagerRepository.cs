using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;

namespace DAL.Repositories.Interfaces
{
    public interface IManagerRepository
    {

        Employee GetManagerByUserId(string userId);
        IEnumerable<Employee> GetAllManagers();
        Employee? GetManagerByEmployeeId(int id);

        Employee? GetManagerById(int id);
        void AddManager(Employee manager);

        //void DeleteManager(int id);

        //void DeleteManager(int ManagerId);


    }
}