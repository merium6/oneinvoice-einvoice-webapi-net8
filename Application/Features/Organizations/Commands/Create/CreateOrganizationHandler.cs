using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Organizations.Commands.Create;
internal sealed class CreateOrganizationHandler : ICommandHandler<CreateOrganizationCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrganizationHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
    {
        var organization = new Organization(
            request.OrgName,
            request.OrgEmail,
            request.OrgAddress
        );

        await _unitOfWork.Organizations.AddAsync(organization);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(organization.Id, "Organization created successfully.");
    }
}