using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class RolePermission : BaseEntity<int> // Use int
{
    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }

    public ApplicationRole Role { get; set; }
    public Permission Permission { get; set; }

    // ✅ Private parameterless constructor for EF Core
    private RolePermission() { }

    // ✅ Public constructor for creating a new RolePermission
    public RolePermission(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    // ✅ Public method to update RolePermission details
    public void UpdatePermission(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

}

