using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;

public class ApplicationRoleConfiguration : IEntityTypeConfiguration<ApplicationRole>
{
    public void Configure(EntityTypeBuilder<ApplicationRole> builder)
    {

        //// Foreign Key for Organization (Nullable)
        //builder.HasOne(r => r.Organization)
        //       .WithMany()
        //       .HasForeignKey(r => r.OrganizationId)
        //       .OnDelete(DeleteBehavior.Restrict); // Prevent accidental deletion

        // Role Permissions Relationship
        //builder.HasMany(r => r.RolePermissions)
        //       .WithOne(rp => rp.Role)
        //       .HasForeignKey(rp => rp.RoleId)
        //       .OnDelete(DeleteBehavior.Cascade); // Delete RolePermissions if Role is deleted

        //// Menu Roles Relationship
        //builder.HasMany(r => r.MenuRoles)
        //       .WithOne(mr => mr.Role)
        //       .HasForeignKey(mr => mr.RoleId)
        //       .OnDelete(DeleteBehavior.Cascade); // Delete MenuRoles if Role is deleted
    }
}