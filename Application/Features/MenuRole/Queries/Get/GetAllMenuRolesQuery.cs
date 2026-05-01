using Application.Abstractions.Messaging;
using Domain.DTO.Menu;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Queries.Get;
public sealed record GetAllMenuRolesQuery(PaginationFilter Filter) : IQuery<PagedResult<MenuRoleDto>>;