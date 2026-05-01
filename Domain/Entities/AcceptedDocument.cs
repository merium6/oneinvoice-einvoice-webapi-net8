using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class AcceptedDocument : BaseEntity<int>
{
    public int SubmissionId { get; private set; }
    public string Uuid { get; private set; } = string.Empty;
    public string? InvoiceCodeNumber { get; private set; }
    public DateTime? DateTimeIssued { get; private set; }
    public DateTime? DateTimeReceived { get; private set; }
    public string Status { get; private set; } = "Submitted";

    public int DocumentSubmissionId { get; private set; }  // Foreign Key to DocumentSubmission
    // Navigation Property
    public DocumentSubmission DocumentSubmission { get; set; } = default!;

    // Constructor for Adding (New Record)
    public AcceptedDocument(int documentSubmissionId,int submissionId, string uuid, string? invoiceCodeNumber = null, DateTime? dateTimeIssued = null, DateTime? dateTimeReceived = null)
    {
        DocumentSubmissionId = documentSubmissionId;
        SubmissionId = submissionId;
        Uuid = uuid;
        InvoiceCodeNumber = invoiceCodeNumber;
        DateTimeIssued = dateTimeIssued;
        DateTimeReceived = dateTimeReceived;
    }

    // Constructor for Updating (Existing Record)
    public AcceptedDocument(int id, int documentSubmissionId, int submissionId, string uuid, string? invoiceCodeNumber, DateTime? dateTimeIssued, DateTime? dateTimeReceived, string status)
    {
        Id = id;
        DocumentSubmissionId = documentSubmissionId;
        SubmissionId = submissionId;
        Uuid = uuid;
        InvoiceCodeNumber = invoiceCodeNumber;
        DateTimeIssued = dateTimeIssued;
        DateTimeReceived = dateTimeReceived;
        Status = status;
    }
}