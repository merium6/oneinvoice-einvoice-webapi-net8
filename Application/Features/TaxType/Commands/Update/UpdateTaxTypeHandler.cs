using Application.Abstractions.Messaging;
using Application.Features.State.Commands.Update;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.TaxType.Commands.Update;

internal sealed class UpdateTaxTypeHandler : ICommandHandler<UpdateTaxTypeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTaxTypeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateTaxTypeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var taxType = await _unitOfWork.TaxType.GetByIdAsync(request.Id);
            if (taxType == null)
                return Result.Failure(new Error("TaxType.NotFound", "TaxType not found."));

            // ✅ Use entity's update method
            taxType.Update(request.name, request.description, request.rate??0);

            _unitOfWork.TaxType.Update(taxType);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Taxtype updated successfully.");
        }
        catch (Exception)
        {

            throw;
        }
        
    }
}
