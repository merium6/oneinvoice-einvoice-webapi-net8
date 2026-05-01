using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Create;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Create
{
    internal sealed class CreateCountryHandler : ICommandHandler<CreateCountryCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateCountryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var country = new Domain.Entities.Country(
                request.name,
                request.code,
                request.dialingCode
            );

                await _unitOfWork.Countries.AddAsync(country);
                await _unitOfWork.SaveChangesAsync();

                return Result.Success(country.Id, "country created successfully.");
            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
