global using MVC_DAL.Models.Department;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace MVC_DAL.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(d => d.Id).UseIdentityColumn(10, 10);
            builder.Property(d => d.name).HasColumnType("varchar(20)");
            builder.Property(d => d.code).HasColumnType("varchar(20)");

            builder.Property(d => d.CreatedOn)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(d => d.LastModifiedOn)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(d => d.IsDeleted)
                   .HasDefaultValue(false);
        }
    }

}
