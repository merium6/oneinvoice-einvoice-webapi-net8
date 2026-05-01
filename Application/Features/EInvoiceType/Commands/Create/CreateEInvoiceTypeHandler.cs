using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.EInvoiceType.Commands.Create;

internal sealed class CreateEInvoiceTypeHandler : ICommandHandler<CreateEInvoiceTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateEInvoiceTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CreateEInvoiceTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var eInvoiceType = new Domain.Entities.EInvoiceType(
            request.code,
            request.description
        );

            await _unitOfWork.EInvoiceType.AddAsync(eInvoiceType);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(eInvoiceType.Id, "EInvoice type created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
