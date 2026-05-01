using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Company : BaseEntity<int> // Use int

{
    public int OrganizationId { get; private set; } // Foreign Key
    public string SupplierName { get; private set; } = string.Empty;
    public string SupplierRegistrationNumber { get; private set; } = string.Empty;
    public string SupplierTIN { get; private set; } = string.Empty;
    public string SupplierTourismTaxNumber { get; private set; } = string.Empty;
    public string SupplierSSTNumber { get; private set; } = string.Empty;
    public int MSICCodeId { get; private set; } // Foreign Key
    public string SupplierEmail { get; private set; } = string.Empty;
    //public string SupplierAddress { get; private set; } = string.Empty;
    public int AddressId { get; private set; } // Foreign Key ✅
    public string SupplierBusinessActivity { get; private set; } = string.Empty;
    public string SupplierContactNumber { get; private set; } = string.Empty;
    public string SecretId { get; private set; } = string.Empty;
    public string ClientId { get; private set; } = string.Empty;

    public  MSICCode MSICCode { get; set; } // Navigation Property
    public virtual  Organization Organization { get; set; } // Navigation Property
    public Address SupplierAddress { get; set; } // ✅ Updated relation
    public  ICollection<UserCompany> UserCompanies { get; set; } = new List<UserCompany>(); // Many-to-Many Relationship

    // ✅ Private parameterless constructor for EF Core
    private Company() { }
    // Public Constructor for Creating a Company Instance

    public Company(
        int orgId,
        int msicCodeId,
        string supplierName,
        string supplierRegistrationNumber,
        string supplierTIN,
        string supplierTourismTaxNumber,
        string supplierSSTNumber,
        string supplierEmail,
        int addressId, // 
        string supplierBusinessActivity,
        string supplierContactNumber,
        string secretId,
        string clientId)
    {
        OrganizationId = orgId;
        MSICCodeId = msicCodeId;
        SupplierName = supplierName ?? throw new ArgumentNullException(nameof(supplierName));
        SupplierRegistrationNumber = supplierRegistrationNumber ?? string.Empty;
        SupplierTIN = supplierTIN ?? string.Empty;
        SupplierTourismTaxNumber = supplierTourismTaxNumber ?? string.Empty;
        SupplierSSTNumber = supplierSSTNumber ?? string.Empty;
        SupplierEmail = supplierEmail ?? throw new ArgumentNullException(nameof(supplierEmail));
        AddressId = addressId; // ✅ Updated
        SupplierBusinessActivity = supplierBusinessActivity ?? string.Empty;
        SupplierContactNumber = supplierContactNumber ?? string.Empty;
        SecretId = secretId ?? string.Empty;
        ClientId = clientId ?? string.Empty;
    }

    // ✅ Public method to update company details (Updates all fields)
    public void UpdateDetails(
        int orgId,
        int msicCodeId,
        string supplierName,
        string supplierRegistrationNumber,
        string supplierTIN,
        string supplierTourismTaxNumber,
        string supplierSSTNumber,
        string supplierEmail,
       int addressId,
        string supplierBusinessActivity,
        string supplierContactNumber,
        string secretId,
        string clientId)
    {
        OrganizationId = orgId;
        MSICCodeId = msicCodeId;
        AddressId = addressId;

        if (!string.IsNullOrWhiteSpace(supplierName)) SupplierName = supplierName;
        if (!string.IsNullOrWhiteSpace(supplierRegistrationNumber)) SupplierRegistrationNumber = supplierRegistrationNumber;
        if (!string.IsNullOrWhiteSpace(supplierTIN)) SupplierTIN = supplierTIN;
        if (!string.IsNullOrWhiteSpace(supplierTourismTaxNumber)) SupplierTourismTaxNumber = supplierTourismTaxNumber;
        if (!string.IsNullOrWhiteSpace(supplierSSTNumber)) SupplierSSTNumber = supplierSSTNumber;
        if (!string.IsNullOrWhiteSpace(supplierEmail)) SupplierEmail = supplierEmail;
        if (!string.IsNullOrWhiteSpace(supplierBusinessActivity)) SupplierBusinessActivity = supplierBusinessActivity;
        if (!string.IsNullOrWhiteSpace(supplierContactNumber)) SupplierContactNumber = supplierContactNumber;
        if (!string.IsNullOrWhiteSpace(secretId)) SecretId = secretId;
        if (!string.IsNullOrWhiteSpace(clientId)) ClientId = clientId;
    }

}
