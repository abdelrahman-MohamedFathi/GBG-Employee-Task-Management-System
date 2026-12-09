using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.PortableExecutable;
using DAL.Models;

namespace DAL.Models
{
    public class AssignTask 
    { 
        [Required , DisplayName("Task id")]
        public int AssignTaskId { get; set; }
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Title")]
        [StringLength(25, ErrorMessage = "The Title must be in range(5 to 25) characters.", MinimumLength = 5)]
        public string Title { get; set; }
        //---------------------------------------------------------------------------------------------------
        [Required, DisplayName("Description")]
        [MinLength(25, ErrorMessage = "The Description must be greater than 25 Character")]
        public string Description { get; set; }
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Status")]
        public string Status { get; set; }
        //---------------------------------------------------------------------------------------------------

        [Required, ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        [InverseProperty("AssignedTasks")]

        public Employee Employee { get; set; }


    }
}
