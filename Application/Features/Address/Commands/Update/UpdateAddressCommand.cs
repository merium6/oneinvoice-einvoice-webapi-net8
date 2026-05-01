using Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Commands.Update;

public sealed record UpdateAddressCommand(int Id, string address1, string address2, string address3, string postalZone, string cityName, int stateId, int countryId) : ICommand;
public sealed record UpdateAddressRequest(string address1, string address2, string address3, string postalZone, string cityName, int stateId, int countryId);
