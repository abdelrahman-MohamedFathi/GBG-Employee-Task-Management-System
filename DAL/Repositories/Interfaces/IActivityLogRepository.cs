using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DAL.Models;
using System.Collections.Generic;

namespace DAL.Repositories.Interfaces
{
    public interface IActivityLogRepository
    {
        IEnumerable<ActivityLog> GetAllLogs();
    }
}

