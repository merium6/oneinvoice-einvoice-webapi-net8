using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.UserManagement.Commands.Create;

//public sealed record CreateUserCommand(
//string FullName,
//string Email,
//string Password,
//string Designation,
//Guid RoleId, // Assign Role to User
// List<(int CompanyId, int OrganizationId)>? CompanyOrganizationPairs
//) : ICommand;


public sealed record CreateUserCommand(
    string FullName,
    string Email,
    string Password,
    string Designation,
    Guid RoleId,
    List<CompanyOrganizationPair>? CompanyOrganizationPairs
) : ICommand;

// Define a separate class for Company-Organization pairs
public sealed class CompanyOrganizationPair
{
    public int CompanyId { get; init; }
    public int OrganizationId { get; init; }
}
