using Application.Abstractions.Messaging;
using Application.Features.ClassificationCode.Commands.Delete;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Country.Commands.Delete
{
    internal sealed class DeleteCountryHandler : ICommandHandler<DeleteCountryCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCountryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteCountryCommand request, CancellationToken cancellationToken)
        {
            var country = await _unitOfWork.Countries.GetByIdAsync(request.Id);
            if (country == null)
                return Result.Failure(new Error("Country.NotFound", "Country not found."));

            await _unitOfWork.Countries.DeleteAsync(request.Id);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success("Country deleted successfully.");
        }
    }
}
