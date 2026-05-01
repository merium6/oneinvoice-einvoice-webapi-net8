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

public class SubMenuConfiguration : BaseEntityConfiguration<SubMenu>
{
    public override void Configure(EntityTypeBuilder<SubMenu> builder)
    {
        base.Configure(builder);

        builder.ToTable("SubMenus");

        builder.HasKey(sm => sm.Id);

        builder.Property(sm => sm.Name)
                    .IsRequired()
                    .HasMaxLength(100);

        builder.Property(sm => sm.Path)
            .IsRequired()
            .HasMaxLength(255); // Assuming reasonable URL length

        builder.Property(sm => sm.DotColor)
            .HasMaxLength(50); // Assuming small color representation

        builder.Property(sm => sm.DotShadow)
            .HasMaxLength(50);

        //builder.HasOne(sm => sm.Menu)
        //    .WithMany(m => m.SubMenus)
        //    .HasForeignKey(sm => sm.MenuId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}
