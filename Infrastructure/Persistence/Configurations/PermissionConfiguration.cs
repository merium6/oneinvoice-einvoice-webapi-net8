using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Infrastructure.Persistence.Configurations.Common;

namespace Infrastructure.Persistence.Configurations;
public class PermissionConfiguration : BaseEntityConfiguration<Permission>
{
    public override void Configure(EntityTypeBuilder<Permission> builder)
    {
        base.Configure(builder);

        builder.ToTable("Permissions");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.ApiEndpoint)
            .IsRequired()
            .HasMaxLength(250);

        //builder.HasOne(p => p.Menu)
        //    .WithMany()
        //    .HasForeignKey(p => p.MenuId)
        //    .OnDelete(DeleteBehavior.NoAction);

        //builder.HasOne(p => p.SubMenu)
        //    .WithMany()
        //    .HasForeignKey(p => p.SubMenuId)
        //    .IsRequired(false)
        //      .OnDelete(DeleteBehavior.NoAction);
    }
}
