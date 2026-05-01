using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Delete;

public sealed record DeleteTaxTypeCommand(int Id) : ICommand;
