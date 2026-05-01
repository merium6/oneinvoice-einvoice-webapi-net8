using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class NotificationQueryParameters
{
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? Type { get; set; }
    public string? Language { get; set; }
    public string? Status { get; set; }
    public int? PageNo { get; set; }
    public int? PageSize { get; set; }
}