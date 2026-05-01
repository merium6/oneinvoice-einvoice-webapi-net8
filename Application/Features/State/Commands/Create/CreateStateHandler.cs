using Application.Abstractions.Messaging;
using Application.Features.EInvoiceType.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.State.Commands.Create;

internal sealed class CreateStateHandler : ICommandHandler<CreateStateCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateStateHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(CreateStateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var state = new Domain.Entities.State(
            request.name,
            request.code,
            request.countryId
        );

            await _unitOfWork.State.AddAsync(state);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(state.Id, "State created successfully.");
        }
        catch (Exception ex)
        {

            throw;
        }

    }
}
