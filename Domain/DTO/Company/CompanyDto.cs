using Domain.Common;
using Domain.DTO.Address;
using Domain.DTO.MSCICode;
using Domain.DTO.UserCompany;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Company
{
    public class CompanyDto : DTOBaseEntity<int>
    {
        public int OrganizationId { get;  set; }
        public string SupplierName { get;  set; } 
        public string SupplierRegistrationNumber { get;  set; } 
        public string SupplierTIN { get;  set; }
        public string SupplierTourismTaxNumber { get;  set; } 
        public string SupplierSSTNumber { get;  set; } 
        public int MSICCodeId { get; private set; }
        public string SupplierEmail { get;  set; } 
       
        public int AddressId { get;  set; } 
        public string SupplierBusinessActivity { get;  set; }
        public string SupplierContactNumber { get;  set; }
        public string SecretId { get;  set; } 
        public string ClientId { get;  set; } 

        public MSCICodeDto MSICCode { get; set; } // Navigation Property
        public Domain.DTO.OrganizationDto.OrganizatonDto Organization { get; set; } // Navigation Property
        public AddressDto SupplierAddress { get; set; } // ✅ Updated relation
        
    }
}
