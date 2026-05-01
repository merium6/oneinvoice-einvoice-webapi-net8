using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService
{
    public class CancelDocumentResponse
    {
        public string Uuid { get; set; } // Unique document ID
        public string Status { get; set; } // Should return "Cancelled"
        public string? Error { get; set; } // Error message if cancellation fails
    }
}
