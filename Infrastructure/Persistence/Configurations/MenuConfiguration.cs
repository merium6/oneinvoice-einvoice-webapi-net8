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

public class MenuConfiguration : BaseEntityConfiguration<Menu>
{
    public override void Configure(EntityTypeBuilder<Menu> builder)
    {
        base.Configure(builder);

        builder.ToTable("Menus");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Path)
           .IsRequired()
           .HasMaxLength(255); // Assuming reasonable URL length

        builder.Property(m => m.Icon)
            .IsRequired()
            .HasMaxLength(100); // Adjust as needed

        //builder.HasMany(m => m.SubMenus)
        //    .WithOne(sm => sm.Menu)
        //    .HasForeignKey(sm => sm.MenuId)
        //    .OnDelete(DeleteBehavior.Cascade);
    }
}