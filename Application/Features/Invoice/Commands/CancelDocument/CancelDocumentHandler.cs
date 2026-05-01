using Application.Abstractions.Messaging;
using Application.Features.Invoice.Commands.Create;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.CancelDocument;

internal sealed class CancelDocumentHandler : ICommandHandler<CancelDocumentCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CancelDocumentHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CancelDocumentCommand request, CancellationToken cancellationToken)
    {

        return Result.Success(1, "Invoice created successfully.");
    }
}
