using Application.Abstractions.Messaging;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
public sealed record GetAllRolePermissionsQuery(PaginationFilter Filter) : IQuery<PagedResult<Domain.Entities.RolePermission>>;