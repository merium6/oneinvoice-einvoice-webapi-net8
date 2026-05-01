using Application.Abstractions.Messaging;
using Application.Abstractions.ThirdParty.LhdnService;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Queries.GetDocumentTypeById;

public sealed record GetDocumentTypeByIdQuery(int DocumentTypeId, int SupplierId) : IQuery<DocumentTypeResponseById>;
