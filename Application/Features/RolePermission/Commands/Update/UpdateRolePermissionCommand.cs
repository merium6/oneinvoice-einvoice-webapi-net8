using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.RolePermission.Commands.Update;
public sealed record UpdateRolePermissionCommand(int Id, Guid RoleId, Guid PermissionId) : ICommand;


public record UpdateRolePermissionRequest(Guid RoleId, Guid PermissionId);