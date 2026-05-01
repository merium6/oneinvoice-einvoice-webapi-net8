using Application.Abstractions.Messaging;
using Application.Features.State.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Create;

internal sealed class CreateTaxTypeHandler : ICommandHandler<CreateTaxTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateTaxTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CreateTaxTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var taxType = new Domain.Entities.TaxType(
            request.name,
            request.description,
            request.rate ?? 0
        );

            await _unitOfWork.TaxType.AddAsync(taxType);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(taxType.Id, "TaxType created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
