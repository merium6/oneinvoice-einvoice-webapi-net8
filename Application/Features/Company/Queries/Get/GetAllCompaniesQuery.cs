using Application.Abstractions.Messaging;
using Domain.DTO.Company;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Queries.Get;
public sealed record GetAllCompaniesQuery(PaginationFilter Filter) : IQuery<PagedResult<CompanyDto>>;