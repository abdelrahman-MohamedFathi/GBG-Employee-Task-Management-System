using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.configurations
{
    public class Employeeconfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("EmployeesTable");
            builder.HasKey(e => e.EmployeeId);

            builder.Property(e=>e.FirstName).IsRequired().HasMaxLength(20).HasDefaultValue("Unknown");

            builder.Property(e => e.LastName).IsRequired().HasMaxLength(20).HasDefaultValue("Unknown");

            builder.Property(e=>e.Salary).IsRequired();
            builder.Property(e => e.ImagePath)
                   .HasDefaultValue("~/Files/Images/DefaultEmployee.jpg");


            // Relations
            builder.HasOne(e => e.Manager)
                   .WithMany(m => m.Employees)
                   .HasForeignKey(e => e.ManagerId)
                   .OnDelete(DeleteBehavior.SetNull); 


            builder.HasOne(e => e.Department)
                   .WithMany(d => d.Employees)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.AssignedTasks)
                   .WithOne(t => t.Employee)
                   .HasForeignKey(t => t.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship between Employee and User (Identity)
            builder.HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Employee>(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
