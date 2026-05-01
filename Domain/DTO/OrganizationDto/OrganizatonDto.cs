using Domain.Common;
using Domain.DTO.Company;
using Domain.DTO.UserCompany;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.OrganizationDto
{
    public class OrganizatonDto : DTOBaseEntity<int>
    {
        public string OrgName { get;  set; }
        public string OrgEmail { get;  set; }
        public string OrgAddress { get;  set; }
        
    }
}
