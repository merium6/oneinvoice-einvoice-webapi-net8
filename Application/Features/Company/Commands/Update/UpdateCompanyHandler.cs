using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Update;
internal sealed class UpdateCompanyHandler : ICommandHandler<UpdateCompanyCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCompanyHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(request.Id);
        if (company == null)
            return Result.Failure(new Error("Company.NotFound", "Company not found."));

        // Fetch and update the associated address
        var address = await _unitOfWork.Address.GetByIdAsync(company.AddressId);
        if (address == null)
            return Result.Failure(new Error("Address.NotFound", "Address not found."));

        address.Update(
        request.Address.Address1,
        request.Address.Address2 ?? "",
        request.Address.Address3 ?? "",
        request.Address.PostalZone,
        request.Address.CityName,
        request.Address.StateId,
        request.Address.CountryId
        );

        _unitOfWork.Address.Update(address);

        // Use the entity method to update values
        company.UpdateDetails(
            request.OrgId,
            request.MSICCodeId,
            request.SupplierName,
            request.SupplierRegistrationNumber,
            request.SupplierTIN,
            request.SupplierTourismTaxNumber,
            request.SupplierSSTNumber,
            request.SupplierEmail,
            company.AddressId,
            request.SupplierBusinessActivity,
            request.SupplierContactNumber,
            request.SecretId,
            request.ClientId
        );

        _unitOfWork.Companies.UpdateAsync(company);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Buyer updated successfully.");
    }
}