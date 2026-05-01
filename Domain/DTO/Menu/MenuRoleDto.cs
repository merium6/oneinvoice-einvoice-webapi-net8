using Domain.Common;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Menu
{
    public class MenuRoleDto : DTOBaseEntity<int>
    {
        public Guid RoleId { get;  set; }
        public int MenuId { get;  set; }
        public int? SubMenuId { get;  set; } // ✅ Optional, because some menus have no submenus

        public ApplicationRole Role { get; set; }
        public MenuDto Menu { get; set; }
        public SubMenu? SubMenu { get; set; }

    }
}
