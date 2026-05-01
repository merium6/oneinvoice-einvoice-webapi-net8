using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class DocumentTypeVersionResponse
{
    public string InvoiceTypeCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string VersionNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? ActiveFrom { get; set; }
    public DateTime? ActiveTo { get; set; }
}
