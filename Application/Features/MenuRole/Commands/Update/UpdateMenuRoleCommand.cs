using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Update;
public sealed record UpdateMenuRoleCommand(
    int Id,
    Guid RoleId,
    int MenuId,
    int? SubMenuId
) : ICommand;

public record UpdateMenuRoleRequest(
    Guid RoleId,
    int MenuId,
    int? SubMenuId
);