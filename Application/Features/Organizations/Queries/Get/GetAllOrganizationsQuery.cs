using Application.Abstractions.Messaging;
using Domain.DTO.OrganizationDto;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Queries.Get;
public sealed record GetAllOrganizationsQuery(PaginationFilter Filter) : IQuery<PagedResult<OrganizatonDto>>;