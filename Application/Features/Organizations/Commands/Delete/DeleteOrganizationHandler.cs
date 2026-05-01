using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Delete;

internal sealed class DeleteOrganizationHandler : ICommandHandler<DeleteOrganizationCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteOrganizationHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.Organizations.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure(new Error("Organization.NotFound", "Organization not found."));

        await _unitOfWork.Organizations.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Organization deleted successfully.");
    }
}