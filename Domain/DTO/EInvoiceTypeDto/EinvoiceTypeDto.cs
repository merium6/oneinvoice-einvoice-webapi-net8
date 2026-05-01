using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.EInvoiceTypeDto
{
    public class EinvoiceTypeDto : DTOBaseEntity<int>
    {
        public string Code { get;  set; }
        public string Description { get;  set; }
    }
}
