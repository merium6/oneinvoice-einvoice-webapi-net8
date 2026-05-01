using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Create;

public sealed record CreateAddressCommand(string address1, string address2, string address3, string postalZone, string cityName, int stateId, int countryId) : ICommand;
