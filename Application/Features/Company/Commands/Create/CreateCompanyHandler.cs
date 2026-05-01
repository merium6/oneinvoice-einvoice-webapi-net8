using Application.Abstractions.Messaging;
using Application.Features.Company.Commands.Create;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal sealed class CreateCompanyHandler : ICommandHandler<CreateCompanyCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCompanyHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        // Create Address First
        var address = new Address(
            request.Address.Address1,
            request.Address.Address2 ?? "",
            request.Address.Address3 ?? "",
            request.Address.PostalZone,
            request.Address.CityName,
            request.Address.StateId,
            request.Address.CountryId
        );

        await _unitOfWork.Address.AddAsync(address);
        await _unitOfWork.SaveChangesAsync();

        var company = new Company(
            request.OrgId,
            request.MSICCodeId,
            request.SupplierName,
            request.SupplierRegistrationNumber,
            request.SupplierTIN,
            request.SupplierTourismTaxNumber,
            request.SupplierSSTNumber,
            request.SupplierEmail,
           address.Id,
            request.SupplierBusinessActivity,
            request.SupplierContactNumber,
            request.SecretId,
            request.ClientId
        );

        await _unitOfWork.Companies.AddAsync(company);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success(company.Id, "Company created successfully.");
    }
}