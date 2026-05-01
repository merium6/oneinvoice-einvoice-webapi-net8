using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService.DTO
{
    public class EmailTemplateDTO
    {
        public string? EmailBody { get; set; }
        public string? EmailSubject { get; set; }    
        public byte[] PdfBytes { get; set; }
        public string? FileName { get; set; }
    }
}
