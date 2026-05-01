using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; private set; }
    public string Designation { get; private set; } // User's job title or role
    // Security Fields
    public byte[] Salt { get; private set; } // 16-byte salt for password hashing
    public string CipherHeader { get; private set; } // Metadata for encryption

    // Audit Fields (Directly Added)
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;
    public string? UpdatedBy { get;  private set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public string? OtpCode { get; private set; } = string.Empty;
    public DateTime? OTPExpiryTime { get; private set; }
    public bool IsUsed { get; private set; } = false;
    public ICollection<UserCompany> UserCompanies { get; set; } // Many-to-Many Relationship
    public ICollection<ApplicationUserRole> UserRoles { get; set; } = new List<ApplicationUserRole>();

    // ✅ Constructor for Creating a New User
    public ApplicationUser(string fullName, string email, string designation, byte[] salt, string cipherHeader) 
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Email = email;
        UserName = email; // Ensuring username matches email
        Designation = designation;
        Salt = salt;
        CipherHeader = cipherHeader;
    }

    // ✅ Method for Updating User Details
    public void Update(string fullName, string designation, string email, byte[] salt, string cipherHeader ,bool isActive, bool isDeleted)
    {
        FullName = fullName;
        Designation = designation;
        Email = email;
        UserName = email; // Ensuring username matches email
        Designation = designation;
        Salt = salt;
        CipherHeader = cipherHeader;
        IsActive = isActive;
        IsDeleted = isDeleted;
        UpdatedAt = DateTime.UtcNow;
    }

    public async Task OTPUpdate(string? otpCode,DateTime? oTPExpiryTime,bool isUsed)
    {
        OtpCode = otpCode;  
        OTPExpiryTime = oTPExpiryTime;
        IsUsed = isUsed;
    }
    // ✅ Soft Delete Method
    public void SoftDelete(string updatedBy)
    {
        IsDeleted = true;
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
        UpdatedBy = updatedBy;
    }
}
