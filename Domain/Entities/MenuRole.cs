using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class MenuRole : BaseEntity<int> // Use int
{ 
    public Guid RoleId { get; private set; }
    public int MenuId { get; private set; }
    public int? SubMenuId { get; private set; } // ✅ Optional, because some menus have no submenus

    public ApplicationRole Role { get; set; }
    public Menu Menu { get; set; }
    public SubMenu? SubMenu { get; set; } // ✅ Added relationship

    // ✅ Private parameterless constructor for EF Core
    private MenuRole() { }

    // ✅ Public constructor for creating a new MenuRole
    public MenuRole(Guid roleId, int menuId, int? subMenuId)
    {
        RoleId = roleId;
        MenuId = menuId;
        SubMenuId = subMenuId;
    }

    // ✅ Public method to update menu role details
    public void UpdateDetails(Guid roleId, int menuId, int? subMenuId)
    {
        RoleId = roleId;
        MenuId = menuId;
        SubMenuId = subMenuId;
    }
}

