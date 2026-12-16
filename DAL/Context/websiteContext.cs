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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Employee>()
                .HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }


        // public virtual DbSet<User> Users { get; set; }


        //public virtual DbSet<User> Users { get; set; }

        //public virtual DbSet<IdentityUser> Users { get; set; }
        //public virtual DbSet<IdentityRole> Roles { get; set; }






    }
}
