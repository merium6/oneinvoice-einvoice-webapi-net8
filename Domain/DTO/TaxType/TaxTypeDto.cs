using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.TaxType
{
    public class TaxTypeDto : DTOBaseEntity<int>
    {
        public string Code { get;  set; }
        public string Description { get;  set; }
        public decimal? Rate { get;  set; }
    }
}
