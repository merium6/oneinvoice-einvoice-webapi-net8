using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Create;
public sealed record CreateMenuRoleCommand(
    Guid RoleId,
    int MenuId,
    int? SubMenuId
) : ICommand;
