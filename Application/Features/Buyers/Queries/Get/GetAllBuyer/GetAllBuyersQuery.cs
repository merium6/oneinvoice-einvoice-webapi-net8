using Application.Abstractions.Messaging;
using Domain.DTO.Buyer;
using Domain.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Queries.Get.GetAllBuyer;

public sealed record GetAllBuyersQuery(PaginationFilter Filter) : IQuery<PagedResult<BuyerDto>>;

