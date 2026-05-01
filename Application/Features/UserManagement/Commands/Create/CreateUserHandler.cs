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

namespace Application.Features.UserManagement.Commands.Create;

internal sealed class CreateUserHandler : ICommandHandler<CreateUserCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<ApplicationUser> _passwordHasher;

    public CreateUserHandler(IUnitOfWork unitOfWork, IPasswordHasher<ApplicationUser> passwordHasher)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 🔹 Check if User Already Exists
        var existingUser = await _unitOfWork.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (existingUser is not null)
        {
            return Result.Failure(new Error("User.AlreadyExists", "User with this email already exists."));
        }

        // 🔹 Check if Role Exists
        var roleExists = await _unitOfWork.Roles.GetByIdAsync(request.RoleId);
        if (roleExists is null)
        {
            return Result.Failure(new Error("Role.NotFound", "Specified role does not exist."));
        }

        //// 🔹 Generate Salt
        //var salt = new byte[16];
        //new Random().NextBytes(salt);

        // 🔹 Generate Salt and Hash Password Using PasswordManager
        var passwordResult = PasswordManager.CreatePasswordHash(request.Email, request.Password);

        // 🔹 Create User
        var user = new ApplicationUser(
            request.FullName,
            request.Email,
            request.Designation,
            passwordResult.Salt,
            passwordResult.CipherHeader // CipherHeader
        );

        // 🔹 Assign Password Hash
        user.PasswordHash = passwordResult.HashedPassword;

        // 🔹 Assign User to Role
        var userRole = new IdentityUserRole<Guid>
        {
            UserId = user.Id,
            RoleId = request.RoleId
        };

        // 🔹 Assign User to Multiple Companies & Organizations (if provided)
        List<UserCompany> userCompanies = new();
        if (request.CompanyOrganizationPairs is not null && request.CompanyOrganizationPairs.Any())
        {
            //var companyIds = request.CompanyOrganizationPairs.Select(x => x.CompanyId).ToList();
            //var organizationIds = request.CompanyOrganizationPairs.Select(x => x.OrganizationId).ToList();

            // Extract unique Companies and Organizations separately
            var companyIds = request.CompanyOrganizationPairs.Select(x => x.CompanyId).Distinct().ToList();
            var organizationIds = request.CompanyOrganizationPairs.Select(x => x.OrganizationId).Distinct().ToList();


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

            userCompanies = request.CompanyOrganizationPairs.Select(pair =>
                new UserCompany(user.Id, pair.CompanyId, pair.OrganizationId)).ToList();
        }

        // 🔹 Save Everything Using Unit of Work
        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.UserRoles.AssignRoleAsync(userRole);
        if (userCompanies.Any())
        {
            await _unitOfWork.UserCompanies.AddRangeAsync(userCompanies);
        }
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(user.Id, "User created and assigned successfully.");
    }
}
