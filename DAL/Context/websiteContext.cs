using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Abstractions;
using DAL.Models;

namespace DAL.Context
{
    public class websiteContext : IdentityDbContext<User>
    {
        public websiteContext(DbContextOptions<websiteContext> options) : base(options)
        {
        }
        
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //}

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<AssignTask> AssignTasks { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }


        // public virtual DbSet<User> Users { get; set; }


        //public virtual DbSet<User> Users { get; set; }

        //public virtual DbSet<IdentityUser> Users { get; set; }
        //public virtual DbSet<IdentityRole> Roles { get; set; }






    }
}
