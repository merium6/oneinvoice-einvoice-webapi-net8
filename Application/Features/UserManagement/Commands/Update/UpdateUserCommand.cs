using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Commands.Update;
public sealed record UpdateUserCommand(
    Guid Id,
    string FullName,
    string Email,
    string Designation,
    bool IsActive,
    bool IsDeleted,
    Guid RoleId, // Assign Role to User
    List<(int CompanyId, int OrganizationId)>? CompanyOrganizationPairs
) : ICommand;


public record UpdateUserRequest(
    string FullName,
    string Email,
    string Designation,
    bool IsActive,
    bool IsDeleted,
    Guid RoleId, // Assign Role to User
    List<(int CompanyId, int OrganizationId)>? CompanyOrganizationPairs
);