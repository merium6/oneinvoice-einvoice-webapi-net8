using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Update;
public sealed record UpdateOrganizationCommand(int Id, string OrgName, string OrgEmail, string OrgAddress) : ICommand;

public sealed record UpdateOrganizationRequest(string OrgName, string OrgEmail, string OrgAddress);