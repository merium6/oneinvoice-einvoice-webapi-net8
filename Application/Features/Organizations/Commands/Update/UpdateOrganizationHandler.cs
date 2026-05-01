using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Update;
internal sealed class UpdateOrganizationHandler : ICommandHandler<UpdateOrganizationCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrganizationHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var organization = await _unitOfWork.Organizations.GetByIdAsync(request.Id);
        if (organization == null)
            return Result.Failure(new Error("Organization.NotFound", "Organization not found."));

        // ✅ Use entity's update method
        organization.Update(request.OrgName, request.OrgEmail, request.OrgAddress);

        _unitOfWork.Organizations.Update(organization);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Organization updated successfully.");
    }
}