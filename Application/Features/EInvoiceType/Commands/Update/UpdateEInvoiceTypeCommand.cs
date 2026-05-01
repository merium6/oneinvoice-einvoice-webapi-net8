using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Update;

public sealed record UpdateEInvoiceTypeCommand(int id, string code, string description) : ICommand;
public sealed record UpdateEInvoiceTypeRequest(string code, string description);
