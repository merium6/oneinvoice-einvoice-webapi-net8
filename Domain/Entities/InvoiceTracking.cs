using Domain.Common;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;

public class InvoiceTracking : BaseEntity<int>
{
    public int InvoiceId { get; private set; }
    public Invoice? Invoice { get; set; }
    public int SupplierId { get; private set; }
    public Company Supplier { get; set; }
    public string InvoiceNumber { get; private set; }
    public string SubmissionUid { get; private set; }
    public string Uuid { get; private set; }
    public string InvoiceLhdnStatus { get; private set; } 
    
    public InvoiceTracking(string invoiceNumber, int supplierId, int invoiceId, string? invoiceLhdnStatus = null, string? submissionUid = null, string? uuid = null)
    {
        InvoiceNumber = invoiceNumber;
        SupplierId = supplierId;
        InvoiceId = invoiceId;
        InvoiceLhdnStatus = invoiceLhdnStatus;
        SubmissionUid = submissionUid;
        Uuid = uuid;
    }
    public InvoiceTracking(int id,string invoiceNumber, int supplierId, int invoiceId, string? invoiceLhdnStatus = null, string? submissionUid = null, string? uuid = null)
    {
        Id = id;
        InvoiceNumber = invoiceNumber;
        SupplierId = supplierId;
        InvoiceId = invoiceId;
        SubmissionUid = submissionUid;
        Uuid = uuid;
    }
    public void SetLhdnDetails(string? uuid = null, string? status = null, string? submissionUid = null)
    {
        Uuid = uuid;
        InvoiceLhdnStatus = status;
        SubmissionUid = submissionUid;
    }
}
