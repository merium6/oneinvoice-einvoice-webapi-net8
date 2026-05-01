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

public class OrganizationConfiguration : BaseEntityConfiguration<Organization>
{
    public override void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrgName)
           .IsRequired()
           .HasMaxLength(150);

        builder.Property(o => o.OrgEmail)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(o => o.OrgAddress)
             .IsRequired()
            .HasMaxLength(250);
    }
}
