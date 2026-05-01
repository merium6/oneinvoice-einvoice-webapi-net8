using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Update;

public sealed record UpdatedBuyerCommand
(
    int Id,
    string Name,
    string TIN,
    string IDType,
    string IdentificationNumber,
    string SSTRegistrationNumber,
    string? Email,
    int AddressId,
    string ContactNumber,
    updatedAddressDto Address
) : ICommand;
public record UpdateBuyerRequest
(
    string Name,
    string TIN,
    string IDType,
    string IdentificationNumber,
    string SSTRegistrationNumber,
    string? Email,
    int AddressId,
    string ContactNumber,
    updatedAddressDto Address

);

public record updatedAddressDto(
    string Address1,
    string? Address2,
    string? Address3,
    string PostalZone,
    string CityName,
    int StateId,
    int CountryId
);