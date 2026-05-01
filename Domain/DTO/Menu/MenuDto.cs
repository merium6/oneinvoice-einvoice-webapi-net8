using Domain.Common;
using Domain.DTO.Permission;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Menu
{
    public class MenuDto : DTOBaseEntity<int>
    {
        public string Name { get;  set; }
        public string Path { get;  set; } 
        public string Icon { get;  set; } 
        public ICollection<SubMenu> SubMenus { get; set; }
        public ICollection<PermissionDto> Permissions { get; set; }
        public ICollection<MenuRole> MenuRoles { get; set; }
    }
}
