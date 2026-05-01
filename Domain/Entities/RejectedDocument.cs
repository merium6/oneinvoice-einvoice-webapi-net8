using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class RejectedDocument : BaseEntity<int>
{
    public int SubmissionId { get; private set; }
    public string? InvoiceCodeNumber { get; private set; }
    public DateTime? DateTimeReceived { get; private set; }
    public DateTime? DateTimeRejected { get; private set; }
    public int DocumentSubmissionId { get; private set; }  // Foreign Key to DocumentSubmission


    // Foreign key to the InvoiceResponseError entity
    public int? ErrorId { get; private set; }  // Optional, as errors might not exist for every rejected document

    // Navigation property for the related error
    public InvoiceResponseError? ErrorDetails { get; private set; }

    // Navigation Property
    public DocumentSubmission DocumentSubmission { get; set; } = default!;

    // Constructor for Adding (New Record)
    public RejectedDocument(int documentSubmissionId, int submissionId, int? errorId = null, DateTime? dateTimeReceived = null, DateTime? dateTimeRejected = null)
    {
        DocumentSubmissionId = documentSubmissionId;
        SubmissionId = submissionId;
        ErrorId = errorId;
        DateTimeReceived = dateTimeReceived;
        DateTimeRejected = dateTimeRejected;
    }

    // Constructor for Updating (Existing Record)
    public RejectedDocument(int id, int documentSubmissionId, int submissionId, int? errorId, DateTime? dateTimeReceived, DateTime? dateTimeRejected)
    {
        Id = id;
        DocumentSubmissionId = documentSubmissionId;
        SubmissionId = submissionId;
        ErrorId = errorId;
        DateTimeReceived = dateTimeReceived;
        DateTimeRejected = dateTimeRejected;
    }
}
