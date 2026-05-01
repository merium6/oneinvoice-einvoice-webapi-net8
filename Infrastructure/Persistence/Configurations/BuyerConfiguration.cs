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
public class BuyerConfiguration : BaseEntityConfiguration<Buyer>
{
    public override void Configure(EntityTypeBuilder<Buyer> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(b => b.TIN)
            .IsRequired()
            .HasMaxLength(14);

        builder.Property(i => i.IDType) // Added IDType property
           .HasMaxLength(50);

        builder.Property(b => b.IdentificationNumber)
            .IsRequired()
            .HasMaxLength(20); // Max length varies (NRIC, PASSPORT, BRN, ARMY)

        builder.Property(b => b.SSTRegistrationNumber)
            .IsRequired()
            .HasMaxLength(35);

        builder.Property(b => b.Email)
            .HasMaxLength(320);

        builder.Property(b => b.ContactNumber)
            .IsRequired()
            .HasMaxLength(20);

        // Foreign Key - Address
        builder.HasOne(b => b.Address)
            .WithMany() // Assuming Address has no navigation back to Buyer
            .HasForeignKey(b => b.AddressId)
            .OnDelete(DeleteBehavior.Restrict); // Prevent accidental address deletion
    }
}