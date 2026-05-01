using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Update;

public sealed record UpdateCountryCommand(int Id, string name, string code, string dialingCode) : ICommand;
public sealed record UpdateCountryRequest(string name, string code, string dialingCode);

