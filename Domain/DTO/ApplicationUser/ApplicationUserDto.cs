using Domain.Common;
using Domain.DTO.UserCompany;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.ApplicationUser
{
    public class ApplicationUserDto : DTOBaseEntity<Guid>
    {
        public string FullName { get;  set; }
        public string Designation { get;  set; } 
        public string Email { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
       
    }
}
