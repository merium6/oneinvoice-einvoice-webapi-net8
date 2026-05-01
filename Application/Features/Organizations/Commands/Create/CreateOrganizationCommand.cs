using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Create;
public sealed record CreateOrganizationCommand(string OrgName, string OrgEmail, string OrgAddress) : ICommand;