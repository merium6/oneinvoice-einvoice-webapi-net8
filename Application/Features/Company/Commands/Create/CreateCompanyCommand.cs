using Application.Abstractions.Messaging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Create;
public sealed record CreateCompanyCommand(
    int OrgId,
    int MSICCodeId,
    string SupplierName,
    string SupplierRegistrationNumber,
    string SupplierTIN,
    string SupplierTourismTaxNumber,
    string SupplierSSTNumber,
    string SupplierEmail,
    string SupplierBusinessActivity,
    string SupplierContactNumber,
    string SecretId,
    string ClientId,
    AddressDto Address // Add Address as a separate object
) : ICommand;

public record AddressDto(
    string Address1,
    string? Address2,
    string? Address3,
    string PostalZone,
    string CityName,
    int StateId,
    int CountryId
);

