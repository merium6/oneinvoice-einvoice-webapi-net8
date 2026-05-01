using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Country
{
    public class CountryDto : DTOBaseEntity<int>
    {
        public string Name { get;  set; }
        public string Code { get;  set; }
        public string DialingCode { get;  set; }
    }
}
