using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using DAL.Context;
using DAL.Models;

namespace BLL.Helpers
{
    public class LogHelper
    {
        private readonly websiteContext db;
        private readonly IHttpContextAccessor _accessor;

        public LogHelper(websiteContext context, IHttpContextAccessor accessor)
        {
            db = context;
            _accessor = accessor;
        }

        public void Log(string entity, string entityName, string operation, bool isSuccess, string? extra = null)
        {
            var http = _accessor.HttpContext;
            var routeData = http?.GetRouteData();

            var log = new ActivityLog
            {
                UserName = http?.User?.Identity?.Name ?? "Anonymous",
                ControllerName = routeData?.Values["controller"]?.ToString(),
                ActionName = routeData?.Values["action"]?.ToString(),
                Entity = entity,
                EntityName = entityName,
                OperationType = operation,
                OperationStatus = isSuccess ? "Success" : "Failed",
                AdditionalData = extra,
                FinalMessage = isSuccess    ? $"{entity} '{entityName}' was {operation}ed successfully."
                                            : $"{entity} '{entityName}' failed to {operation}."
            };

            db.ActivityLogs.Add(log);
            db.SaveChanges();
        }
    }
}
