using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Buyer : BaseEntity<int>
{
    public string Name { get; private set; } = string.Empty; // Buyer's Name
    public string TIN { get; private set; } = string.Empty; // Buyer's TIN
    public string IDType { get; private set; } = string.Empty;
    public string IdentificationNumber { get; private set; } = string.Empty; // Buyer's Registration/ID/Passport Number
    public string SSTRegistrationNumber { get; private set; } = ""; 
    public string? Email { get; private set; } // Buyer's Email (Optional)
    public int AddressId { get; private set; } // Foreign Key to Address
    public string ContactNumber { get; private set; } = string.Empty; // Buyer's Contact Number

    // Navigation Properties
    public Address Address { get; set; } // Relation with Address

    // ✅ Private parameterless constructor for EF Core
    private Buyer() { }

    // ✅ Constructor for Creating a Buyer Instance
    public Buyer(
         string name,
         string tin,
         string identificationNumber,
         string idType,
         string sstRegistrationNumber,
         string? email,
         int addressId,
         string contactNumber)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        TIN = tin ?? throw new ArgumentNullException(nameof(tin));
        IdentificationNumber = identificationNumber ?? throw new ArgumentNullException(nameof(identificationNumber));
        IDType = idType ?? throw new ArgumentNullException(nameof(idType)); // Initialize IDType
        SSTRegistrationNumber = !string.IsNullOrWhiteSpace(sstRegistrationNumber) ? sstRegistrationNumber : "";
        Email = email;
        AddressId = addressId;
        ContactNumber = contactNumber ?? throw new ArgumentNullException(nameof(contactNumber));
    }

    public void UpdateDetails(
        string name,
        string tin,
        string identificationNumber,
        string idType,
        string sstRegistrationNumber,
        string? email,
        int addressId,
        string contactNumber)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name;
        if (!string.IsNullOrWhiteSpace(tin)) TIN = tin;
        if (!string.IsNullOrWhiteSpace(identificationNumber)) IdentificationNumber = identificationNumber;
        if (!string.IsNullOrWhiteSpace(idType)) IDType = idType; // Update IDType
        if (!string.IsNullOrWhiteSpace(sstRegistrationNumber)) SSTRegistrationNumber = sstRegistrationNumber;
        Email = email;
        AddressId = addressId;
        if (!string.IsNullOrWhiteSpace(contactNumber)) ContactNumber = contactNumber;
    }
}