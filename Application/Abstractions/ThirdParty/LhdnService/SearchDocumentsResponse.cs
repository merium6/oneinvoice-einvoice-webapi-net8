using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class SearchDocumentsResponse
{
    public List<DocumentItem>? Documents { get; set; }
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}

public class DocumentItem
{
    public string? Uuid { get; set; }
    public string? SubmissionUid { get; set; }
    public string? InternalId { get; set; }
    public string? TypeName { get; set; }
    public string? IssuerTin { get; set; }
    public string? IssuerName { get; set; }
    public string? ReceiverName { get; set; }
    public DateTime? DateTimeIssued { get; set; }
    public decimal? TotalSales { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? Total { get; set; }
    public string? Status { get; set; }
}
