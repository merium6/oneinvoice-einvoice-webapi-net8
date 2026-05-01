using Application.Abstractions.Messaging;
using Domain.DTO.ClassificationCode;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Queries.Get;
public sealed record GetClassificationCodeByIdQuery(int Id) : IQuery<ClassificationCodeDto>;
    
