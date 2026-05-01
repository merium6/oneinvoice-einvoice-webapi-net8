using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Commands.Create;

public sealed record CreateNewBuyerCommand
(
    string Name,
    string TIN,
    string IDType,
    string IdentificationNumber,
    string SSTRegistrationNumber,
    string? Email,
    string ContactNumber,
    CreateAddressDto Address

) : ICommand;

public record CreateAddressDto(
    string Address1,
    string? Address2,
    string? Address3,
    string PostalZone,
    string CityName,
    int StateId,
    int CountryId
);

