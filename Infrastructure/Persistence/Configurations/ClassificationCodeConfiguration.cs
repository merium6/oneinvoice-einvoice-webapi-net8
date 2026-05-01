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
    public class ClassificationCodeConfiguration : BaseEntityConfiguration<ClassificationCode>
    {
        public override void Configure(EntityTypeBuilder<ClassificationCode> builder)
        {
            // Assign schema "GeneralSettings" to the ClassificationCode table
            builder.ToTable("ClassificationCodes", "GeneralSettings");  // "ClassificationCodes" is the table name, "GeneralSettings" is the schema name

            builder.HasKey(cc => cc.Id);

            builder.Property(cc => cc.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(cc => cc.Description)
                .HasMaxLength(250);

            //builder.ToTable("ClassificationCodes");
        }
    }
}
