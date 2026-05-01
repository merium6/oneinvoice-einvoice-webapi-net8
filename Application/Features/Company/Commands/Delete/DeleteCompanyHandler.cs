using Application.Abstractions.Messaging;
using Domain.Interfaces;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Company.Commands.Delete;
internal sealed class DeleteCompanyHandler : ICommandHandler<DeleteCompanyCommand>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCompanyHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(request.Id);
        if (company == null)
            return Result.Failure(new Error("Company.NotFound", "Company not found."));

        // ✅ Check if the company is in use (e.g., referenced in invoices, Usercompany, etc.)
        bool isCompanyInUse = await _unitOfWork.IsCompanyInUseAsync(request.Id);
        if (isCompanyInUse)
            return Result.Failure(new Error("Company.InUse", "Company is currently referenced and cannot be deleted."));

        await _unitOfWork.Companies.DeleteAsync(request.Id);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Company deleted successfully.");
    }
}
