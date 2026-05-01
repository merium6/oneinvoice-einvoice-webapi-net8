using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Create;

public sealed record CreateCurrencyCommand(string code, string name, string symbol) : ICommand;

