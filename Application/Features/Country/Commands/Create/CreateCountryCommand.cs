using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Create;

public sealed record CreateCountryCommand(string name, string code, string dialingCode) : ICommand;

