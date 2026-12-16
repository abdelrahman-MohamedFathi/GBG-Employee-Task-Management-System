using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace task.ViewModels
{
    public class EditTaskViewModel
    {
        public int AssignTaskId { get; set; }

        public int EmployeeId { get; set; }

        [DisplayName("Title")]
        [StringLength(25, ErrorMessage = "The Title must be in range(5 to 25) characters.", MinimumLength = 5)]
        public string? Title { get; set; }

        [DisplayName("Description")]
        [MinLength(25, ErrorMessage = "The Description must be greater than 25 Character")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [DisplayName("Status")]
        public string Status { get; set; } = string.Empty;

        public bool CanEditDetails { get; set; }
    }
}
