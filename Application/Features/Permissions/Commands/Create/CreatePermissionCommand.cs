using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Create;
public sealed record CreatePermissionCommand(
    string Name,
    string ApiEndpoint,
    int? MenuId,
    int? SubMenuId
) : ICommand;