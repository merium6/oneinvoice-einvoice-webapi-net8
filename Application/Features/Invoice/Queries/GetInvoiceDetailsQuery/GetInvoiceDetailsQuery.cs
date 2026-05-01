using Application.Abstractions.Messaging;
using Application.Features.Invoice.Queries.GetInvoiceDetailsQuery.Dtos;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceDetailsQuery;

public sealed record GetInvoiceDetailsQuery(
    int? InvoiceId,
    string? InvoiceNumber,
    string? Uuid
) : IQuery<GenerateQrCodeInvoiceDto>;