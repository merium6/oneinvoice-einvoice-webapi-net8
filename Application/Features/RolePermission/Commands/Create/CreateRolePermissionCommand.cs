using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Create;
public sealed record CreateRolePermissionCommand(Guid RoleId, Guid PermissionId) : ICommand;