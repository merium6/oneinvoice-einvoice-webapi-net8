using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Update;

public sealed record UpdateTaxTypeCommand(int Id, string name, string description, decimal? rate) : ICommand;
public sealed record UpdateTaxTypeRequest(string name, string description, decimal rate);
