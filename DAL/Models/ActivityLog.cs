using task.Models.Enums;

namespace DAL.Models
{
    public class ActivityLog 
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string OperationType { get; set; }

        public string OperationStatus { get; set; }

        public string Entity { get; set; }

        public string EntityName { get; set; }

        public string ControllerName { get; set; }

        public string ActionName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? AdditionalData { get; set; }

        public string? FinalMessage { get; set; }
    }
}