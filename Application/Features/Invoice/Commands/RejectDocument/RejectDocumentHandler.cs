using Application.Abstractions.Messaging;
using Application.Features.Invoice.Commands.Create;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Invoice.Commands.RejectDocument;

internal sealed class RejectDocumentHandler : ICommandHandler<RejectDocumentCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public RejectDocumentHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(RejectDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            //var rejectDocument = Domain.Entities.RejectedDocument{

            //}
        }
        catch (Exception)
        {

            throw;
        }


        return Result.Success(1, "Invoice created successfully.");
    }
}
