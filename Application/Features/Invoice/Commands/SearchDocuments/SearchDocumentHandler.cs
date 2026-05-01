using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.SearchDocuments;

internal sealed class SearchDocumentHandler : ICommandHandler<SearchDocumentCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public SearchDocumentHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(SearchDocumentCommand searchDocumentCommand, CancellationToken cancellationToken)
    {
        return Result.Success(1 ,"Invoice created successfully.");
    }
}
