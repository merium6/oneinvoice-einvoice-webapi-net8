using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class GetSubmissionResponse
{
    public string SubmissionUid { get; set; } = string.Empty;
    public int DocumentCount { get; set; }
    public DateTime DateTimeReceived { get; set; }
    public string OverallStatus { get; set; } = string.Empty;
    public List<DocumentSummary> DocumentSummary { get; set; } = new();
}

public class DocumentSummary
{
    public string Uuid { get; set; } = string.Empty;
    public string SubmissionUid { get; set; } = string.Empty;
    public string LongId { get; set; } = string.Empty;
    public string InternalId { get; set; } = string.Empty;
    public string TypeName { get; set; } = string.Empty;
    public string TypeVersionName { get; set; } = string.Empty;
    public string IssuerTin { get; set; } = string.Empty;
    public string IssuerName { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public DateTime DateTimeIssued { get; set; }
    public DateTime DateTimeReceived { get; set; }
    public DateTime DateTimeValidated { get; set; }
    public decimal TotalExcludingTax { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public decimal TotalPayableAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? CancelDateTime { get; set; }
    public DateTime? RejectRequestDateTime { get; set; }
    public string DocumentStatusReason { get; set; } = string.Empty;
    public string CreatedByUserId { get; set; } = string.Empty;
}
