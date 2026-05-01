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
public class MenuRoleConfiguration : BaseEntityConfiguration<MenuRole>
{
    public override void Configure(EntityTypeBuilder<MenuRole> builder)
    {
        base.Configure(builder);

        builder.ToTable("MenuRoles");

        builder.HasKey(mr => mr.Id);

        //builder.HasOne(mr => mr.Role)
        //    .WithMany()
        //    .HasForeignKey(mr => mr.RoleId)
        //    .OnDelete(DeleteBehavior.Cascade);

        //builder.HasOne(mr => mr.Menu)
        //    .WithMany()
        //    .HasForeignKey(mr => mr.MenuId)
        //     .OnDelete(DeleteBehavior.NoAction);

        //builder.HasOne(mr => mr.SubMenu)
        //    .WithMany()
        //    .HasForeignKey(mr => mr.SubMenuId)
        //    .IsRequired(false)
        //      .OnDelete(DeleteBehavior.NoAction);
    }
}
