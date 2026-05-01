using Application.Abstractions.Messaging;
using Domain.DTO.EInvoiceTypeDto;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Queries.Get;

public sealed record GetAllEInvoiceTypeQuery(PaginationFilter Filter) : IQuery<PagedResult<EinvoiceTypeDto>>;
