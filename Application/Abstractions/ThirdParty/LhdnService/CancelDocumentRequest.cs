using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService
{
    public class CancelDocumentRequest
    {
        public string Status { get; set; } = "cancelled"; // Only "cancelled" is allowed
        public string Reason { get; set; } // Max 300 characters
    }
}
