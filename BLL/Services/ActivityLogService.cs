// BLL/Services/ActivityLogService.cs
using BLL.Services.Interfaces;
using DAL.Models;
using DAL.Repositories.UnitOfWork;
using System.Collections.Generic;

namespace BLL.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActivityLogService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ActivityLog> GetAllLogs()
        {
            return _unitOfWork.ActivityLogs.GetAllLogs();
        }
    }
}
