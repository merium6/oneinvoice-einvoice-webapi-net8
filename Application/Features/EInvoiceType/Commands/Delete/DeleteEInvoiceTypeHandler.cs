using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Delete;

internal sealed class DeleteEInvoiceTypeHandler : ICommandHandler<DeleteEInvoiceTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEInvoiceTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteEInvoiceTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var organization = await _unitOfWork.EInvoiceType.GetByIdAsync(request.id);
            if (organization == null)
                return Result.Failure(new Error("EInvoiceType.NotFound", "EInvoiceType not found."));

            await _unitOfWork.EInvoiceType.DeleteAsync(request.id);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("EInvoiceType deleted successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }
        
    }
}
