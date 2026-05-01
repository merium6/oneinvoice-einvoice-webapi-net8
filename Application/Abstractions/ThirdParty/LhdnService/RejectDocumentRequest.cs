using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;

public class RejectDocumentRequest
{
    public string Status { get; set; } = "rejected";
    public string Reason { get; set; } = string.Empty;
}