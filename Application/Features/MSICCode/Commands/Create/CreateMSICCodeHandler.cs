using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Shared;

namespace Application.Features.MSICCode.Commands.Create;
internal sealed class CreateMSICCodeHandler : ICommandHandler<CreateMSICCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateMSICCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateMSICCodeCommand request, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.MSICCategories.GetByIdAsync(request.CategoryId);
        if (category == null)
        {
            return Result.Failure(new Error("MSICCategory.NotFound", "MSIC Category not found."));
        }

        if (!string.IsNullOrWhiteSpace(request.Code))
        {
            var existingCode = await _unitOfWork.MSICCodes.FirstOrDefaultAsync(x => x.Code == request.Code);
            if (existingCode != null)
            {
                return Result.Failure(new Error("MSICCode.Duplicate", "MSIC Code already exists."));
            }
        }

        var msicCode = new Domain.Entities.MSICCode(request.CategoryId, request.Code, request.Description);

        await _unitOfWork.MSICCodes.AddAsync(msicCode);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(msicCode.Id, "MSIC Code created successfully.");
    }
}