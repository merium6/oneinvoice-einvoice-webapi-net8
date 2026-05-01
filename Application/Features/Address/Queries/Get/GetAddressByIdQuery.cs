using Application.Abstractions.Messaging;
using Domain.DTO.Address;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Address.Queries.Get;

public sealed record GetAddressByIdQuery(int Id) : IQuery<AddressDto>;
