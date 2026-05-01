using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class ApplicationUserRole : IdentityUserRole<Guid>
{
    public DateTime AssignedAt { get; private set; } = DateTime.UtcNow;
    public string AssignedBy { get; private set; }  = string.Empty;
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ApplicationRole Role { get; set; } = null!;

    // ✅ Constructor
    public ApplicationUserRole(Guid userId, Guid roleId, string assignedBy)
    {
        UserId = userId;
        RoleId = roleId;
        
        AssignedBy = assignedBy;
        AssignedAt = DateTime.UtcNow;
    }
}
