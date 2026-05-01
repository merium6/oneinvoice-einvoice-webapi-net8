using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Create;

public sealed record CreateStateCommand(string name, string code, int countryId) : ICommand;
