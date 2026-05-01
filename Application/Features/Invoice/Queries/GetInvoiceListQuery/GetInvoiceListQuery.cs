using Application.Abstractions.Messaging;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetInvoiceListQuery;
public sealed record GetInvoiceListQuery(PaginationFilter Filter, string? Status) : IQuery<PagedResult<Domain.Entities.Invoice>>;
