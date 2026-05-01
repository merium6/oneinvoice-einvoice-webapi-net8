using Domain.Common;
using Domain.DTO.Country;
using Domain.DTO.State;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Address
{
    public class AddressDto : DTOBaseEntity<int>
    {
        public string Address1 { get; private set; }
        public string? Address2 { get; private set; }
        public string? Address3 { get; private set; }
        public string PostalZone { get; private set; }
        public string CityName { get; private set; }
        public int StateId { get; private set; }
        public StateDto State { get; private set; }
        public int CountryId { get; private set; }
        public CountryDto countryDto { get; private set; }
        public AddressDto()
        {
            
        }
    }
}
