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

public class UserCompanyConfiguration : BaseEntityConfiguration<UserCompany>
{
    public override void Configure(EntityTypeBuilder<UserCompany> builder)
    {
        builder.HasKey(uc => uc.Id);


        builder.Property(uc => uc.CompanyId)
            .IsRequired();

        builder.Property(uc => uc.OrganizationId)
            .IsRequired();

        // Foreign Key Relationships
        //builder.HasOne(uc => uc.User)
        //    .WithMany(u => u.UserCompanies)
        //    .HasForeignKey(uc => uc.UserId)
        //    .OnDelete(DeleteBehavior.NoAction);

        //builder.HasOne(uc => uc.Company)
        //    .WithMany(c => c.UserCompanies)
        //    .HasForeignKey(uc => uc.CompanyId)
        //    .OnDelete(DeleteBehavior.NoAction);

        //builder.HasOne(uc => uc.Organization)
        //    .WithMany(o => o.UserCompanies)
        //    .HasForeignKey(uc => uc.OrganizationId)
        //   .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(uc => uc.Organization)
            .WithMany(o => o.UserCompanies)
            .HasForeignKey(uc => uc.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction); // Change CASCADE to NoAction to prevent conflict
    }
}