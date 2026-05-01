using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Commands.Delete;
internal sealed class DeleteUserHandler : ICommandHandler<DeleteUserCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteUserHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Check if user exists
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
        if (user == null)
            return Result.Failure(new Error("User.NotFound", "User not found."));

        // 🔹 Remove User Roles
        var existingUserRoles = await _unitOfWork.UserRoles.FirstOrDefaultAsync(request.UserId);
        if (existingUserRoles is not null)
            await _unitOfWork.UserRoles.RemoveRoleAsync(request.UserId);

        // 🔹 Remove User Companies
        var existingUserCompanies = await _unitOfWork.UserCompanies.GetByUserIdAsync(request.UserId);
        if (existingUserCompanies.Any())
            await _unitOfWork.UserCompanies.RemoveRangeAsync(existingUserCompanies);

        // 🔹 Remove User (Final Step)
        await _unitOfWork.Users.DeleteAsync(request.UserId);

        // 🔹 Save changes
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("User deleted successfully.");
    }
}