using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Update;
public sealed record UpdatePermissionCommand(
    Guid Id,
    string Name,
    string ApiEndpoint,
    int? MenuId,
    int? SubMenuId
) : ICommand;

public record UpdatePermissionRequest(string Name, string ApiEndpoint, int? MenuId, int? SubMenuId);