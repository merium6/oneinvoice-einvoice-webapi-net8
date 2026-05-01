using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.DTO.EmailDto
{
    public class SendEmailDto
    {
        public string InvoiceNumber { get; set; }   
        public int SupplierNumber { get; set; } 
    }
}
