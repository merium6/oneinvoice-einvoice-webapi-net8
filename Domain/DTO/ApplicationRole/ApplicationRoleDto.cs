using Domain.Common;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Role
{
    public class ApplicationRoleDto : DTOBaseEntity<Guid>
    {
        public int? OrganizationId { get;  set; }
        public string? Name { get; set; }
        public string? NormalizedName { get; set; }
        public string? ConcurrencyStamp { get; set; }
        public  Domain.DTO.OrganizationDto.OrganizatonDto? Organization { get; set; }
    }
}
