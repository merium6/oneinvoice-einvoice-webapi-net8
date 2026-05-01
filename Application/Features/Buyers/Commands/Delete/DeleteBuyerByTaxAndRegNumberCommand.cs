using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Delete;

public sealed record DeleteBuyerByTaxAndRegNumberCommand(string TaxNumber , string RegistrationNumber) : ICommand;
