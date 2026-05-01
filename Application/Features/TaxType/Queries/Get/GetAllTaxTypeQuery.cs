using Application.Abstractions.Messaging;
using Domain.DTO.TaxType;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Queries.Get;

public sealed record GetAllTaxTypeQuery(PaginationFilter Filter) : IQuery<PagedResult<TaxTypeDto>>;
