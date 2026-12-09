// DAL/Repositories/ActivityLogRepository.cs
using DAL.Context;
using DAL.Models;
using DAL.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repositories
{
    public class ActivityLogRepository : IActivityLogRepository
    {
        private readonly websiteContext _context;

        public ActivityLogRepository(websiteContext context)
        {
            _context = context;
        }

        public IEnumerable<ActivityLog> GetAllLogs()
        {
            return _context.ActivityLogs.OrderByDescending(x => x.CreatedAt).ToList();
        }
    }
}
