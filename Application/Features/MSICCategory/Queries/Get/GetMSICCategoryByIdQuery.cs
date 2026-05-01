using Application.Abstractions.Messaging;
using Domain.DTO.MSICCategory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.MSICCategory.Queries.Get;
public sealed record GetMSICCategoryByIdQuery(int Id) : IQuery<MSICCategoryDto>;
