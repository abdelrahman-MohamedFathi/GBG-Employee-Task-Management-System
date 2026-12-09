using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using DAL.Models;

namespace DAL.Models
{
    public class Department
    {
        [Key]
        [Required , DisplayName("Id")]
        public int DepartmentId { get; set; }
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Name")]
        [StringLength(30, ErrorMessage = "The Department Name must be in range (3 to 30) characters.", MinimumLength = 3)]
        public string DepartmentName { get; set; }
        //---------------------------------------------------------------------------------------------------
        [DisplayName("Capacity")]
        public List<Employee> Employees { get; set; } = new List<Employee>();

    }
}
