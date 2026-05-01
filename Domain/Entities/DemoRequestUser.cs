using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class DemoRequestUser : CommonBaseEntity<int>
    {
        public string FullName { get; private set; } = string.Empty;
        public string PhoneNo { get; private set; } = string.Empty;
        public string CompanyName { get; private set; } = string.Empty;
        public string CountryName { get; private set; } = string.Empty;
        public string OfficalEmail { get; private set; } = string.Empty;
        public string UserRole { get; private set; } = string.Empty;
        public string Help { get; private set; } = string.Empty;
        public DateTime? DemoDateTime { get; private set; }
        public DemoRequestUser()
        {
            
        }
        public DemoRequestUser(string fullName,string phoneNo,string companyName,string countryName,string officalEmail,string userRole,string help,DateTime? dateTime)
        {
            FullName = fullName;
            PhoneNo = phoneNo;
            CompanyName = companyName;
            CountryName = countryName;
            OfficalEmail = officalEmail;
            UserRole = userRole;
            Help = help;
            DemoDateTime = dateTime;
                
        }

    }
}
