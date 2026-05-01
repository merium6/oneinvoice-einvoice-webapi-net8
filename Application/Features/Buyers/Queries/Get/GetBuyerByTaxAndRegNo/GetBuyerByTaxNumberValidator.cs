using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Buyers.Queries.Get.GetBuyerByTaxAndRegNo;

    public sealed class GetBuyerByTaxNumberValidator : AbstractValidator<GetBuyerByTaxNumberQuery>
    {
        public GetBuyerByTaxNumberValidator()
        {
            RuleFor(x => x.TaxNumber)
        .NotEmpty().WithMessage("Tax number  is required.");
            RuleFor(x => x.RegistrationNumber)
                .NotEmpty().WithMessage("Registration number is required");
        
        }
    }

