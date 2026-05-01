using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MenuRole.Commands.Create;
internal sealed class CreateMenuRoleHandler : ICommandHandler<CreateMenuRoleCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenuRoleHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateMenuRoleCommand request, CancellationToken cancellationToken)
    {
        var menuRole = new Domain.Entities.MenuRole(
            request.RoleId,
            request.MenuId,
            request.SubMenuId
        );

        await _unitOfWork.MenuRoles.AddAsync(menuRole);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(menuRole.Id, "Menu role assigned successfully.");
    }
}
