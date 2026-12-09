using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DAL.configurations
{
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        { 
            builder.ToTable("DepartmentTable");
            builder.HasKey(e => e.DepartmentId);
            builder.HasIndex(e => e.DepartmentName).IsUnique();


            // Properties
            builder.Property(d => d.DepartmentName)
                   .IsRequired()
                   .HasMaxLength(30);

            // Relations
            builder.HasMany(d => d.Employees)
                   .WithOne(e => e.Department)
                   .HasForeignKey(e => e.DepartmentId)
                   .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
