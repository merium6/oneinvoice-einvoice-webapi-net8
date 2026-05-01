using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Role.Commands.Create;

public sealed record CreateRoleCommand(string Name, int? OrganizationId) : ICommand;

