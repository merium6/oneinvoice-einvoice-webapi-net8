using Application.Abstractions.Messaging;
using Domain.DTO.Role;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Queries.Get;

public sealed record GetAllRolesQuery(PaginationFilter Filter) : IQuery<PagedResult<ApplicationRoleDto>>;