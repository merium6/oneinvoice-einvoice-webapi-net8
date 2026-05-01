using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Currency.Commands.Update;

public sealed record UpdateCurrencyCommand(int Id, string code, string name, string symbol) : ICommand;
public sealed record UpdateCurrencyRequest(string code, string name, string symbol);
