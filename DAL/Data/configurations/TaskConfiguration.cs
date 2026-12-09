using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.Data.configurations
{
    public class TaskConfiguration : IEntityTypeConfiguration<AssignTask>
    {
        public void Configure(EntityTypeBuilder<AssignTask> builder)
        {
            builder.ToTable("AssignTasksTable");
            builder.HasKey(t => t.AssignTaskId);

            // Properties
            builder.Property(t => t.Title)
                   .IsRequired()
                   .HasMaxLength(25);

            builder.Property(t => t.Description)
                   .IsRequired();

            builder.Property(t => t.Status)
                   .IsRequired();

            builder.Property(t => t.EmployeeId)
                   .IsRequired();

            // Relations
            builder.HasOne(t => t.Employee)
                   .WithMany(e => e.AssignedTasks)
                   .HasForeignKey(t => t.EmployeeId)
                   .OnDelete(DeleteBehavior.Cascade); // لو Employee اتحذف، المهمات تتحذف


            
        }
    }
}
