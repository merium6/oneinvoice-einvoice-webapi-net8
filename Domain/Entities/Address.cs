using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Domain.Entities
{
    public class Address : BaseEntity<int>
    {
        public string Address1 { get; private set; }
        public string? Address2 { get; private set; }
        public string? Address3 { get; private set; }
        public string PostalZone { get; private set; }
        public string CityName { get; private set; }
        public int StateId { get; private set; }
        public State State { get; private set; }
        public int CountryId { get; private set; }
        public Country Country { get; private set; }
        public Address(string address1, string address2,string address3, string postalZone, string cityName, int stateId ,int countryId)
        {
            Address1 = address1;
            Address2 = address2;
            Address3 = address3;
            PostalZone = postalZone;
            CityName = cityName;
            StateId = stateId;
            CountryId = countryId;
        }
        public void Update(string address1, string address2, string address3, string postalZone, string cityName, int stateId, int countryId)
        {
            Address1 = address1;
            Address2 = address2;
            Address3 = address3;
            PostalZone = postalZone;
            CityName = cityName;
            StateId = stateId;
            CountryId = countryId;
        }
    }
}
