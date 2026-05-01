using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Commands.Create;
internal sealed class CreateMSICCategoryHandler : ICommandHandler<CreateMSICCategoryCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateMSICCategoryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateMSICCategoryCommand request, CancellationToken cancellationToken)
    {
        var msicCategory = new Domain.Entities.MSICCategory(request.Code, request.Description);

        await _unitOfWork.MSICCategories.AddAsync(msicCategory);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(msicCategory.Id, "MSIC category created successfully.");
    }
}
