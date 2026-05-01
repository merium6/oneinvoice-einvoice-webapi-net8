using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class SearchDocumentsRequest
{
    public string? Uuid { get; set; }
    public DateTime? SubmissionDateFrom { get; set; }
    public DateTime? SubmissionDateTo { get; set; }
    public int? PageSize { get; set; }
    public int? PageNo { get; set; }
    public DateTime? IssueDateFrom { get; set; }
    public DateTime? IssueDateTo { get; set; }
    public string? InvoiceDirection { get; set; }
    public string? Status { get; set; }
    public string? DocumentType { get; set; }
    public string? SearchQuery { get; set; }
}