using Application.Abstractions.Messaging;
using Domain.DTO.MSICCategory;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Queries.Get;

public sealed record GetAllMSICCategoriesQuery(PaginationFilter Filter) : IQuery<PagedResult<MSICCategoryDto>>;
