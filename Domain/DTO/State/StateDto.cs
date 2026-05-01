using Domain.Common;
using Domain.DTO.Country;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.State
{
    public class StateDto : DTOBaseEntity<int>
    {
        public string Name { get;  set; }
        public string Code { get;  set; }
        public int CountryId { get;  set; }
        public CountryDto Country { get;  set; }
    }
}
