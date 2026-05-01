using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class State : BaseEntity<int>
    {
        public string Name { get; private set; }
        public string Code { get; private set; }
        public int CountryId { get; private set; }
        public Country Country { get; private set; }
        public State(string name, string code, int countryId)
        {
            Name = name;
            Code = code;
            CountryId = countryId;
        }
        public void Update(string name, string code, int countryId)
        {
            Name = name;
            Code = code;
            CountryId = countryId;
        }
    }
}
