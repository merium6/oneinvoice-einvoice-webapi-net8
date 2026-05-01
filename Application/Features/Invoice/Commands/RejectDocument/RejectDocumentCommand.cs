using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.RejectDocument;

public sealed record RejectDocumentCommand(int documentId, string reason) : ICommand;
