using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Commands.Update;
public sealed record UpdateRoleCommand(
    Guid Id,
    string Name,
    int? OrganizationId
) : ICommand;

public record UpdateRoleRequest(
    string Name,
    int? OrganizationId
);