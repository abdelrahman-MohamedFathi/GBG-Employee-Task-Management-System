using System.ComponentModel;
using System.ComponentModel.DataAnnotations;        
using System.ComponentModel.DataAnnotations.Schema;
using DAL.Models;
using Microsoft.AspNetCore.Http;

namespace DAL.Models
{
    public class Employee 
    {

        [Key]
        [Required, DisplayName("Id")]
        public int EmployeeId { get; set; }
        //---------------------------------------------------------------------------------------------------
        [StringLength(20, ErrorMessage = "The Name must be in range (2 to 20) characters.", MinimumLength = 2)]
        [DisplayName("First Name")]
        public string FirstName { get; set; } = "UnKnown"; 
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Last Name")]
        [StringLength(20, ErrorMessage = "The Name must be in range (2 to 20) characters.", MinimumLength = 2)]
        public string LastName { get; set; }
        //---------------------------------------------------------------------------------------------------
        [NotMapped , DisplayName("Name")]
        public string FullName => FirstName + " " + LastName;
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Salary")]
        [Range(1000, 100000000, ErrorMessage = "Salary must be in range (1000 -> 100000000)")]
        public int Salary { get; set; }
        //---------------------------------------------------------------------------------------------------
        [ DisplayName("Image")]
        public string? ImagePath { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
        //---------------------------------------------------------------------------------------------------
        [DisplayName("Manager Id")]
        public int? ManagerId { get; set; }
        //---------------------------------------------------------------------------------------------------
        [DisplayName("Manager Name")]
        public Employee? Manager { get; set; } 
        //---------------------------------------------------------------------------------------------------

        [Required, ForeignKey(nameof(Department)), DisplayName("DepartmentId Id")]
        public int DepartmentId { get; set; }
        //---------------------------------------------------------------------------------------------------
        [Required , DisplayName("Department")]
        public Department Department { get; set; }
        //---------------------------------------------------------------------------------------------------

        [DisplayName("Is Manager")]
        public bool IsManager   { get; set; }
        //---------------------------------------------------------------------------------------------------

        [DisplayName("User")]
        public string? UserId { get; set; }

        //---------------------------------------------------------------------------------------------------

        public ICollection<AssignTask>? AssignedTasks { get; set; }
        public ICollection<Employee>? Employees { get; set; }

        public User? User { get; set; } 


    }
}
