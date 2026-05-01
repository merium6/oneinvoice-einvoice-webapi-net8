using Application.Abstractions.Messaging;
using Domain.DTO.Country;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Queries.Get;

public sealed record GetAllCountriesQuery(PaginationFilter Filter) : IQuery<PagedResult<CountryDto>>;
