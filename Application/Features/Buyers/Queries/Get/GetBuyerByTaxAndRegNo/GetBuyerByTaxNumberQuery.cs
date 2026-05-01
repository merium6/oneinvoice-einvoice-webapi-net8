using Application.Abstractions.Messaging;
using Domain.DTO.Buyer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Queries.Get.GetBuyerByTaxAndRegNo;

public sealed record GetBuyerByTaxNumberQuery(string TaxNumber , string RegistrationNumber) : IQuery<BuyerDto>;

