using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService.DTO;
using Domain.DTO.EmailDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.SenPdfInvoice;

public sealed record SendInvoicePdfToBuyerQuery(List<SendEmailDto> SendEmailDto) : IQuery<List<EmailStatusDto>>;
