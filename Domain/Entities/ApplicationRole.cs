
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class ApplicationRole : IdentityRole<Guid>
{

    public int? OrganizationId { get; private set; }
    public virtual Organization? Organization { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public ICollection<MenuRole> MenuRoles { get; set; } = new List<MenuRole>();

    // ✅ Constructor for creating a new role
    public ApplicationRole(string name, int? organizationId = null) : base(name)
    {
        OrganizationId = organizationId;
    }

    // ✅ Method for updating role details
    public void Update(string name, int? organizationId)
    {
        Name = name;
        OrganizationId = organizationId;
    }
}

