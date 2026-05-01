using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class GetRecentDocumentsResponse
{
    public List<DocumentDetail> Documents { get; set; } = new();
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class DocumentDetail
{
    public string Uuid { get; set; }
    public string SubmissionUID { get; set; }
    public string LongId { get; set; }
    public string InternalId { get; set; }
    public string TypeName { get; set; }
    public string TypeVersionName { get; set; }
    public string IssuerTin { get; set; }
    public string ReceiverId { get; set; }
    public string ReceiverName { get; set; }
    public DateTime DateTimeIssued { get; set; }
    public DateTime DateTimeReceived { get; set; }
    public DateTime DateTimeValidated { get; set; }
    public decimal TotalSales { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetAmount { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; }
}