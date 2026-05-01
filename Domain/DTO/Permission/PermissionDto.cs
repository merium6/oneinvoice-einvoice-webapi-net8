using Domain.Common;
using Domain.DTO.Menu;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Permission
{
    public class PermissionDto : DTOBaseEntity<Guid>
    {
        public int? MenuId { get;  set; }
        public int? SubMenuId { get;  set; }
        public string Name { get;  set; }
        public string ApiEndpoint { get;  set; }

        public MenuDto Menu { get; set; }
        public SubMenu SubMenu { get; set; }
    }
}
