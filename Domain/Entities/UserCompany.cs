using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class UserCompany : BaseEntity<int>
{
    public Guid UserId { get; private set; } // Foreign Key to ApplicationUser
    public int CompanyId { get; private set; } // Foreign Key to Company
    public int OrganizationId { get; private set; } // Foreign Key to Organization

    public ApplicationUser User { get; set; } // Navigation Property
    public Company Company { get; set; } // Navigation Property
    public Organization Organization { get; set; }

    // ✅ Private parameterless constructor for EF Core
    private UserCompany() { }

    // ✅ Public constructor for creating a new UserCompany instance
    public UserCompany(Guid userId, int companyId, int organizationId)
    {
        UserId = userId;
        CompanyId = companyId;
        OrganizationId = organizationId;
    }

    // ✅ Public method to update UserCompany details
    public void UpdateUserCompany(Guid userId, int companyId, int organizationId)
    {
        UserId = userId;
        CompanyId = companyId;
        OrganizationId = organizationId;
    }
}