using Application.Abstractions.Messaging;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Shared;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Commands.Update;
public sealed class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateUserCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Find Existing User
        var user = await _unitOfWork.Users.GetByIdAsync(request.Id);
        if (user is null)
        {
            return Result.Failure(new Error("User.NotFound", "User not found."));
        }

        // 🔹 Check if Role Exists
        var roleExists = await _unitOfWork.Roles.GetByIdAsync(request.RoleId);
        if (roleExists is null)
        {
            return Result.Failure(new Error("Role.NotFound", "Specified role does not exist."));
        }

        // 🔹 Update User Properties
        user.Update(request.FullName, request.Designation, request.Email, user.Salt, user.CipherHeader, request.IsActive, request.IsDeleted);

        // 🔹 Assign Role to User
        var existingUserRole = await _unitOfWork.UserRoles.FirstOrDefaultAsync(user.Id);
        if (existingUserRole is not null)
        {
            await _unitOfWork.UserRoles.RemoveRoleAsync(user.Id);
        }

        var newUserRole = new IdentityUserRole<Guid>
        {
            UserId = user.Id,
            RoleId = request.RoleId
        };
        await _unitOfWork.UserRoles.AssignRoleAsync(newUserRole);

        // 🔹 Handle Company & Organization Assignments
        var existingUserCompanies = await _unitOfWork.UserCompanies.GetByUserIdAsync(user.Id);
        await _unitOfWork.UserCompanies.RemoveRangeAsync(existingUserCompanies);

        if (request.CompanyOrganizationPairs is not null && request.CompanyOrganizationPairs.Any())
        {
            var companyIds = request.CompanyOrganizationPairs.Select(x => x.CompanyId).ToList();
            var organizationIds = request.CompanyOrganizationPairs.Select(x => x.OrganizationId).ToList();

            var companies = await _unitOfWork.Companies.GetByIdsAsync(companyIds);
            var organizations = await _unitOfWork.Organizations.GetByIdsAsync(organizationIds);

            if (companies.Count != companyIds.Count)
            {
                return Result.Failure(new Error("Company.NotFound", "Some companies were not found."));
            }
            if (organizations.Count != organizationIds.Count)
            {
                return Result.Failure(new Error("Organization.NotFound", "Some organizations were not found."));
            }

            var userCompanies = request.CompanyOrganizationPairs.Select(pair =>
                new UserCompany(user.Id, pair.CompanyId, pair.OrganizationId)).ToList();

            await _unitOfWork.UserCompanies.AddRangeAsync(userCompanies);
        }

        // 🔹 Save Changes
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(user.Id, "User updated successfully.");
    }
}