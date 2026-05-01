using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class DocumentSubmission : BaseEntity<int>
{
    public string SubmissionUID { get; private set; } = string.Empty;
    public DateTime SubmissionDate { get; private set; } = DateTime.UtcNow;
    public string Status { get; private set; } = "Submitted";
    public int DocumentCount { get; private set; }
    public DateTime? DateTimeReceived { get; private set; } = DateTime.UtcNow;
    public DateTime? DateTimeValidated { get; private set; }
    public string? CreatedByUserId { get; private set; }
    public string? ErrorMessage { get; private set; }

    // Foreign Key to Invoice
    public int InvoiceId { get; private set; }  // This is the FK
    public Invoice Invoice { get; private set; }  // Navigation property to Invoice

    // Navigation Properties
    public List<AcceptedDocument> AcceptedDocuments { get; set; } = new();
    public List<RejectedDocument> RejectedDocuments { get; set; } = new();
    public List<DocumentDetail> DocumentDetails { get; set; } = new();

    // Constructor for Adding (New Record)
    public DocumentSubmission(string submissionUID ,int invoiceId, int documentCount, string? createdByUserId = null, string? errorMessage = null)
    {
        SubmissionUID = submissionUID;
        InvoiceId = invoiceId;
        DocumentCount = documentCount;
        //CreatedByUserId = createdByUserId;
        //ErrorMessage = errorMessage;
    }

    // Constructor for Updating (Existing Record)
    public DocumentSubmission(int id, int invoiceId, int documentCount, string? status, string? createdByUserId, string? errorMessage, DateTime? dateTimeReceived, DateTime? dateTimeValidated)
    {
        Id = id;
        InvoiceId = invoiceId;
        DocumentCount = documentCount;
        Status = status ?? "Submitted";
        CreatedByUserId = createdByUserId;
        ErrorMessage = errorMessage;
        DateTimeReceived = dateTimeReceived;
        DateTimeValidated = dateTimeValidated;
    }
}