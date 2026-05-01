using Application.Abstractions.Messaging;
using Application.Features.Organizations.Commands.Create;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Commands.Create;
internal sealed class CreateClassificationCodeHandler : ICommandHandler<CreateClassificationCodeCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateClassificationCodeHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateClassificationCodeCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var classificationCode = new Domain.Entities.ClassificationCode(
            request.code,
            request.description
        );

            await _unitOfWork.ClassificationCode.AddAsync(classificationCode);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(classificationCode.Id, "classificationCode created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }
        
    }
}
