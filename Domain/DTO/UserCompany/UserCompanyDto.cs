using Domain.Common;
using Domain.DTO.ApplicationUser;
using Domain.DTO.Company;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.UserCompany
{
    public class UserCompanyDto : DTOBaseEntity<int>
    {
        public Guid UserId { get;  set; } 
        public int CompanyId { get;  set; } 
        public int OrganizationId { get;  set; } 

        public ApplicationUserDto User { get; set; } 
        public CompanyDto Company { get; set; } 
        public Domain.DTO.OrganizationDto.OrganizatonDto Organization { get; set; }
    }
}
