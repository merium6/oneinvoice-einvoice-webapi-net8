using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations;

public class RolePermissionConfiguration : BaseEntityConfiguration<RolePermission>
{
    public override void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        base.Configure(builder);

        builder.ToTable("RolePermissions");

        //builder.HasKey(rp => rp.Id);

        //builder.HasOne(rp => rp.Role)
        //    .WithMany()
        //    .HasForeignKey(rp => rp.RoleId)
        //    .OnDelete(DeleteBehavior.Cascade);

        //builder.HasOne(rp => rp.Permission)
        //    .WithMany()
        //    .HasForeignKey(rp => rp.PermissionId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}