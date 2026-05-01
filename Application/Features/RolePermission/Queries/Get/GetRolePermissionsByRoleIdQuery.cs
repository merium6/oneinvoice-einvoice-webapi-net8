using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
public sealed record GetRolePermissionsByRoleIdQuery(Guid RoleId) : IQuery<List<Domain.Entities.RolePermission>>;