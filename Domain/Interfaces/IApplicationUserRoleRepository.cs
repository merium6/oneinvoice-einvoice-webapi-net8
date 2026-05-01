using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IApplicationUserRoleRepository
{
    Task<IdentityUserRole<Guid>?> FirstOrDefaultAsync(Guid userId); // Added method
    Task RemoveRoleAsync(Guid userId);
    Task<List<ApplicationRole>> GetRolesByUserIdAsync(Guid userId);
    Task<List<ApplicationUser>> GetUsersByRoleIdAsync(Guid roleId);
    Task AssignRoleAsync(IdentityUserRole<Guid> userRole);
}
