using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Abstractions.ThirdParty.LhdnService;
public class SearchTaxpayerTinRequest
{
    public string? TaxpayerName { get; set; }
    public string? IdType { get; set; }
    public string? IdValue { get; set; }
}