using Application.Abstractions.Messaging;
using Application.Features.Invoice.Commands.SearchDocuments;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.SearchTaxTin;

internal sealed class SearchTaxPayerTinHandler : ICommandHandler<SearchTaxPayerTinCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public SearchTaxPayerTinHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(SearchTaxPayerTinCommand searchDocumentCommand, CancellationToken cancellationToken)
    {
        return Result.Success(1, "Invoice created successfully.");
    }
}
