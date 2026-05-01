using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Permissions.Commands.Create;
internal sealed class CreatePermissionHandler : ICommandHandler<CreatePermissionCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePermissionHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = new Permission(
                             request.MenuId,
                             request.SubMenuId,
                             request.Name,
                             request.ApiEndpoint
                             );


        await _unitOfWork.Permissions.AddAsync(permission);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(permission.Id, "Permission created successfully.");
    }
}