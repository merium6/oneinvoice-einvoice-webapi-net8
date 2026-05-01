using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class DocumentDetail : BaseEntity<int>
{
    public string Uuid { get; private set; } = string.Empty;
    public string? SubmissionUID { get; private set; }
    public string? InternalId { get; private set; }
    public string TypeName { get; private set; } = string.Empty;
    public string? TypeVersionName { get; private set; }
    public string IssuerTin { get; private set; } = string.Empty;
    public string IssuerName { get; private set; } = string.Empty;
    public string? ReceiverId { get; private set; }
    public string? ReceiverName { get; private set; }
    public DateTime? DateTimeIssued { get; private set; }
    public DateTime? DateTimeReceived { get; private set; }
    public DateTime? DateTimeValidated { get; private set; }
    public decimal TotalExcludingTax { get; private set; }
    public decimal TotalDiscount { get; private set; }
    public decimal TotalNetAmount { get; private set; }
    public decimal TotalPayableAmount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public DateTime? CancelDateTime { get; private set; }
    public DateTime? RejectRequestDateTime { get; private set; }
    public string? DocumentStatusReason { get; private set; }
    public string? CreatedByUserId { get; private set; }
    public int DocumentSubmissionId { get; private set; }  // Foreign Key to DocumentSubmission
    public string DocumentValidationResultStatus { get; private set; }

    // Navigation Property
    public DocumentSubmission? DocumentSubmission { get; set; }
    public List<ValidationStepResult> ValidationStepResults { get; set; } = new();
    public string? LongId { get; private set; }

    // Constructor for Adding (New Record)
    //public DocumentDetail(int documentSubmissionId, string uuid, string typeName, string issuerTin, string issuerName, decimal totalExcludingTax, decimal totalDiscount, decimal totalNetAmount, decimal totalPayableAmount, string status, string? documentStatusReason = null)
    //{
    //    DocumentSubmissionId = documentSubmissionId;
    //    Uuid = uuid;
    //    TypeName = typeName;
    //    IssuerTin = issuerTin;
    //    IssuerName = issuerName;
    //    TotalExcludingTax = totalExcludingTax;
    //    TotalDiscount = totalDiscount;
    //    TotalNetAmount = totalNetAmount;
    //    TotalPayableAmount = totalPayableAmount;
    //    Status = status;
    //    DocumentStatusReason = documentStatusReason;
    //}
    public DocumentDetail(string uuid, string submissionUID, string internalId, string typeName, string typeVersionName, string issuerTin, string issuerName, string receiverId, string receiverName, DateTime? dateTimeIssued, DateTime? dateTimeReceived, DateTime? dateTimeValidated, decimal totalExcludingTax, decimal totalDiscount, decimal totalNetAmount, decimal totalPayableAmount, string status, DateTime? cancelDateTime, DateTime? rejectRequestDateTime, string? documentStatusReason, string? createdByUserId, int documentSubmissionId, string documentValidationResultStatus, string? longId)
    {
        Uuid = uuid;
        SubmissionUID = submissionUID;
        InternalId = internalId;
        TypeName = typeName;
        TypeVersionName = typeVersionName;
        IssuerTin = issuerTin;
        IssuerName = issuerName;
        ReceiverId = receiverId;
        ReceiverName = receiverName;
        DateTimeIssued = dateTimeIssued;
        DateTimeReceived = dateTimeReceived;
        DateTimeValidated = dateTimeValidated;
        TotalExcludingTax = totalExcludingTax;
        TotalDiscount = totalDiscount;
        TotalNetAmount = totalNetAmount;
        TotalPayableAmount = totalPayableAmount;
        Status = status;
        CancelDateTime = cancelDateTime;
        RejectRequestDateTime = rejectRequestDateTime;
        DocumentStatusReason = documentStatusReason;
        CreatedByUserId = createdByUserId;
        DocumentSubmissionId = documentSubmissionId;
        DocumentValidationResultStatus = documentValidationResultStatus;
        LongId = longId;
    }

    // Constructor for Updating (Existing Record)
    public DocumentDetail(int id, int documentSubmissionId, string uuid, string? submissionUID, string? internalId, string typeName, string? typeVersionName, string issuerTin, string issuerName, string? receiverId, string? receiverName, DateTime? dateTimeIssued, DateTime? dateTimeReceived, DateTime? dateTimeValidated, decimal totalExcludingTax, decimal totalDiscount, decimal totalNetAmount, decimal totalPayableAmount, string status, DateTime? cancelDateTime, DateTime? rejectRequestDateTime, string? documentStatusReason, string? createdByUserId, string documentValidationResultStatus, string? longId)
    {
        Id = id;
        DocumentSubmissionId = documentSubmissionId;
        Uuid = uuid;
        SubmissionUID = submissionUID;
        InternalId = internalId;
        TypeName = typeName;
        TypeVersionName = typeVersionName;
        IssuerTin = issuerTin;
        IssuerName = issuerName;
        ReceiverId = receiverId;
        ReceiverName = receiverName;
        DateTimeIssued = dateTimeIssued;
        DateTimeReceived = dateTimeReceived;
        DateTimeValidated = dateTimeValidated;
        TotalExcludingTax = totalExcludingTax;
        TotalDiscount = totalDiscount;
        TotalNetAmount = totalNetAmount;
        TotalPayableAmount = totalPayableAmount;
        Status = status;
        CancelDateTime = cancelDateTime;
        RejectRequestDateTime = rejectRequestDateTime;
        DocumentStatusReason = documentStatusReason;
        CreatedByUserId = createdByUserId;
        DocumentValidationResultStatus = documentValidationResultStatus;
        LongId = longId;
    }
}