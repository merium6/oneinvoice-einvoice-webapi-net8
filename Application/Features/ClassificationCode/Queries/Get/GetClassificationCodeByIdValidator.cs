using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.ClassificationCode.Queries.Get
{
    public sealed class GetClassificationCodeByIdValidator : AbstractValidator<GetClassificationCodeByIdQuery>
    {
        public GetClassificationCodeByIdValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid ClassificationCode ID.");
        }
    }
}
