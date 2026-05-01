using Application.Abstractions.Messaging;
using Application.Features.Company.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Update;
public sealed record UpdateCompanyCommand(
    int Id,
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
    updateAddressDto Address
) : ICommand;

public record UpdateCompanyRequest(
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
     updateAddressDto Address
);
public record updateAddressDto(
    string Address1,
    string? Address2,
    string? Address3,
    string PostalZone,
    string CityName,
    int StateId,
    int CountryId
);

