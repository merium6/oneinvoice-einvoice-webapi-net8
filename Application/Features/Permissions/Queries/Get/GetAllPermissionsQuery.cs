using Application.Abstractions.Messaging;
using Domain.DTO.Permission;
using Domain.Entities;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Queries.Get;
public sealed record GetAllPermissionsQuery(PaginationFilter Filter) : IQuery<PagedResult<PermissionDto>>;