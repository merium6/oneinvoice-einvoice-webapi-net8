using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class DocumentSubmissionResponse
{
    [JsonPropertyName("submissionUID")]
    public string SubmissionUID { get; set; } // Unique submission ID

    [JsonPropertyName("acceptedDocuments")]
    public List<AcceptedDocument> AcceptedDocuments { get; set; } // List of accepted documents

    [JsonPropertyName("rejectedDocuments")]
    public List<RejectedDocument> RejectedDocuments { get; set; } // List of rejected documents
}

public class AcceptedDocument
{
    [JsonPropertyName("uuid")]
    public string Uuid { get; set; } // Unique document ID assigned by e-Invoice system

    [JsonPropertyName("invoiceCodeNumber")]
    public string InvoiceCodeNumber { get; set; } // Internal invoice reference number
}

public class RejectedDocument
{
    [JsonPropertyName("invoiceCodeNumber")]
    public string InvoiceCodeNumber { get; set; }

    [JsonPropertyName("error")]
    public RejectionError Error { get; set; }
}

public class RejectionError
{
    [JsonPropertyName("code")]
    public string Code { get; set; } // e.g., "3"

    [JsonPropertyName("message")]
    public string Message { get; set; } // e.g., "Validation Error"

    [JsonPropertyName("target")]
    public string Target { get; set; } // e.g., "INV-12302"

    [JsonPropertyName("propertyPath")]
    public string PropertyPath { get; set; } // May be null

    [JsonPropertyName("details")]
    public List<RejectionErrorDetail> Details { get; set; }
}

public class RejectionErrorDetail
{
    [JsonPropertyName("code")]
    public string Code { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("target")]
    public string Target { get; set; }

    [JsonPropertyName("propertyPath")]
    public string PropertyPath { get; set; }

    [JsonPropertyName("details")]
    public object Details { get; set; }
}
