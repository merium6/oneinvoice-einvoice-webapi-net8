using Domain.Common;
using Domain.DTO.Permission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Menu
{
    public class SubMenuDto : DTOBaseEntity<int>
    {
        public int MenuId { get;  set; }
        public string Name { get;  set; } 
        public string Path { get;  set; }
        public string DotColor { get;  set; } 
        public string DotShadow { get;  set; } 

        public MenuDto Menu { get; set; }
        public ICollection<PermissionDto> Permissions { get; set; }
    }
}
