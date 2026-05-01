using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.CancelDocument;

public sealed record CancelDocumentCommand(int documentId, string reason) : ICommand;
