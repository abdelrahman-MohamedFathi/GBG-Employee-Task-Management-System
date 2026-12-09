using DAL.Models;
using System.Collections.Generic;

namespace BLL.Services.Interfaces
{
    public interface IActivityLogService
    {
        IEnumerable<ActivityLog> GetAllLogs();
    }
}
