using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.Currency
{
    public class CurrencyCodeDto : DTOBaseEntity<int>
    {
        public string Code { get;  set; }
        public string Name { get;  set; }
        public string Symbol { get;  set; }
    }
}
