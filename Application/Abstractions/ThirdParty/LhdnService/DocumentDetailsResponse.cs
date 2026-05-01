using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class DocumentDetailsResponse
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
    public DateTime? DateTimeIssued { get; set; }
    public DateTime? DateTimeReceived { get; set; }
    public DateTime? DateTimeValidated { get; set; }
    public decimal TotalExcludingTax { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalNetAmount { get; set; }
    public decimal TotalPayableAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? CancelDateTime { get; set; }
    public DateTime? RejectRequestDateTime { get; set; }
    public string DocumentStatusReason { get; set; } = string.Empty;
    public string CreatedByUserId { get; set; } = string.Empty;
    public ValidationResults? ValidationResults { get; set; } = new();
}

public class ValidationResults
{
    public string Status { get; set; } = string.Empty;
    public List<ValidationStepResult> ValidationSteps { get; set; } = new();
}

public class ValidationStepResult
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public ValidationError? Error { get; set; }
}

public class ValidationError
{
    //public List<string> Messages { get; set; } = new();
    public string? PropertyName { get; set; }
    public string? PropertyPath { get; set; }
    public string ErrorCode { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;  // "error" field
    public string? ErrorMS { get; set; }  // "errorMS" field
    public virtual List<ValidationError?> InnerError { get; set; } = new();
}
