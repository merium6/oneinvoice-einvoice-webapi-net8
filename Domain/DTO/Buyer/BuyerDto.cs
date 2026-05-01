using Domain.Common;
using Domain.DTO.Address;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Buyer
{
    public class BuyerDto : DTOBaseEntity<int>
    {
        public string Name { get; set; }
        public string TIN { get; set; }
        public string IDType { get;set; }
        public string IdentificationNumber { get; set; } 
        public string SSTRegistrationNumber { get; set; } 
        public string? Email { get;  set; } 
        public int AddressId { get;  set; } 
        public string ContactNumber { get; set; } 

        // Navigation Properties
        public AddressDto AddressDto { get; set; }
    }
}
