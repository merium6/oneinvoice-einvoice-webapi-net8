using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Queries.Get;
public sealed record GetRolePermissionByIdQuery(int Id) : IQuery<Domain.Entities.RolePermission>;