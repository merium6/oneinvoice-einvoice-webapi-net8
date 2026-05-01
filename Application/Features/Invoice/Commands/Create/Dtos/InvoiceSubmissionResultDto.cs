using Application.Abstractions.ThirdParty.LhdnService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.Create.Dtos;
public class InvoiceSubmissionResultDto
{
    public int InvoiceId { get; set; }
    public bool SubmissionSuccessful { get; set; }
    public DocumentSubmissionResponse SubmissionResponse { get; set; }
}