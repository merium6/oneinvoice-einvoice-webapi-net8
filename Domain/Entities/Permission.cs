using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class Permission : BaseEntity<Guid> // Use Guid
{
    public int? MenuId { get; private set; }
    public int? SubMenuId { get; private set; }
    public string Name { get; private set; }
    public string ApiEndpoint { get; private set; }

    public Menu Menu { get; set; }
    public SubMenu SubMenu { get; set; }
    public ICollection<RolePermission> RolePermissions { get; set; }

    // ✅ Constructor for creating new permissions
    public Permission(int? menuId, int? subMenuId, string name, string apiEndpoint)
    {
        MenuId = menuId;
        SubMenuId = subMenuId;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ApiEndpoint = apiEndpoint ?? throw new ArgumentNullException(nameof(apiEndpoint));
    }

    // ✅ Method for updating permission
    public void Update(int? menuId, int? subMenuId, string name, string apiEndpoint)
    {
        MenuId = menuId;
        SubMenuId = subMenuId;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ApiEndpoint = apiEndpoint ?? throw new ArgumentNullException(nameof(apiEndpoint));
    }
}
