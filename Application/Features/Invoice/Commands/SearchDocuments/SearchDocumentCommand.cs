using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.SearchDocuments;

public sealed record SearchDocumentCommand(SearchDocumentsRequest SearchDocumentsRequest) : ICommand;
