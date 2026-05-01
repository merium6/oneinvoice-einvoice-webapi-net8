using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Update;

public sealed record UpdateStateCommand(int Id, string name, string code, int countryId) : ICommand;
public sealed record UpdateStateRequest(string name, string code, int countryId);
