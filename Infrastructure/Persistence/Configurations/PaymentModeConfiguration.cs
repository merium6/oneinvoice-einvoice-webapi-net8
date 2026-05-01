using Domain.Entities;
using Infrastructure.Persistence.Configurations.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence.Configurations
{
    public class PaymentModeConfiguration : BaseEntityConfiguration<PaymentMode>
    {
        public override void Configure(EntityTypeBuilder<PaymentMode> builder)
        {
            // Assign schema "GeneralSettings" to the PaymentMode table
            builder.ToTable("PaymentModes", "GeneralSettings");  // "PaymentModes" is the table name, "GeneralSettings" is the schema name

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(250);
            //base.Configure(builder);
        }
    }
}
