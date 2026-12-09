using System.ComponentModel;

using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Identity;
using DAL.Models;

namespace DAL.Models
{
    public class User : IdentityUser
    {

        ////---------------------------------------------------------------------------------------------------
        [Required]
        public string ?FirstName { get; set; }

        public string ?LastName { get; set; }
        ////---------------------------------------------------------------------------------------------------

    }
}