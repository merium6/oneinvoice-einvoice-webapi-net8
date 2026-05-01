using Domain.Interfaces;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly EInvoiceDbContext _context;
    public IMenuRepository Menus { get; }
    public ISubMenuRepository SubMenus { get; }
    public IPermissionRepository Permissions { get; }
    public IOrganizationRepository Organizations { get; }
    public ICompanyRepository Companies { get; }
    public IApplicationRoleRepository Roles { get; }
    public IApplicationUserRepository Users { get; }
    public IMenuRoleRepository MenuRoles { get; }
    public IMSICCategoryRepository MSICCategories { get; }
    public IMSICCodeRepository MSICCodes { get; }
    public IRolePermissionRepository RolePermissions { get; }
    public IUserCompanyRepository UserCompanies { get; }
    public IApplicationUserRoleRepository UserRoles { get; }
    public IClassificationCodeRepository ClassificationCode { get; }
    public IEInvoiceTypeRepository EInvoiceType { get; }
    public ICountryRepository Countries { get; }
    public ICurrencyRepository Currency { get; }
    public IStateRepository State { get; }
    public ITaxTypeRepository TaxType { get; }
    public IPaymentModeRepository PaymentMode { get; }
    public IAddressRepository Address { get; }
    public IUnitMeasurementRepository UnitMeasurement { get; }
    public IBuyerRepository Buyers { get; }
    public IInvoiceRepository Invoices { get; }
    public IInvoiceLineItemRepository InvoiceLineItems { get; }
    public IDocumentSubmissionRepository DocumentSubmission { get; }
    public IRejectedDocumentRepository RejectedDocument { get; }
    public IDocumentDetailRepository DocumentDetail { get; }
    public IValidationStepResultRepository ValidationStepResult { get; }
    public IInvoiceResponseErrorRepository InvoiceResponseError { get; }
    public IInvoiceTrackingRepository InvoiceTracking { get; }
    public IInvoiceLogRepository InvoiceLog {  get; }

    public IDemoRequestUserRepository IDemoRequestUser {  get; }

    public IContactUsRepository ContactUs { get; }

    public UnitOfWork(
        EInvoiceDbContext context,
        IMenuRepository menuRepository,
        ISubMenuRepository subMenuRepository,
        IPermissionRepository permissionRepository,
        IOrganizationRepository organizationRepository,
        ICompanyRepository companyRepository,
        IApplicationRoleRepository roleRepository,
        IApplicationUserRepository userRepository,
        IMenuRoleRepository menuRoleRepository,
        IMSICCategoryRepository msicCategoryRepository,
        IMSICCodeRepository msicCodeRepository,
        IRolePermissionRepository rolePermissionRepository,
        IUserCompanyRepository userCompanyRepository,
       IApplicationUserRoleRepository userRoleRepository,
       IClassificationCodeRepository classificationCodeRepository,
       IEInvoiceTypeRepository eInvoiceTypeRepository,
       ICountryRepository country,
       ICurrencyRepository currency,
       IStateRepository state,
       ITaxTypeRepository taxType,
       IPaymentModeRepository paymentModeRepository,
       IAddressRepository address,
       IUnitMeasurementRepository unitMeasurement,
        IBuyerRepository buyerRepository,
        IInvoiceRepository invoiceRepository,
        IInvoiceLineItemRepository invoiceLineItemRepository,
        IDocumentSubmissionRepository documentSubmission,
        IRejectedDocumentRepository rejectedDocument,
        IDocumentDetailRepository documentDetail,
        IValidationStepResultRepository validationStepResult,
        IInvoiceResponseErrorRepository invoiceResponseError ,
        IInvoiceLogRepository invoiceLog,
        IInvoiceTrackingRepository invoiceTracking,
        IDemoRequestUserRepository demoRequestUser,
        IContactUsRepository contactUs
       )
    {
        _context = context;
        Menus = menuRepository;
        SubMenus = subMenuRepository;
        Permissions = permissionRepository;
        Organizations = organizationRepository;
        Companies = companyRepository;
        Roles = roleRepository;
        Users = userRepository;
        MenuRoles = menuRoleRepository;
        MSICCategories = msicCategoryRepository;
        MSICCodes = msicCodeRepository;
        RolePermissions = rolePermissionRepository;
        UserCompanies = userCompanyRepository;
        UserRoles = userRoleRepository;
        ClassificationCode = classificationCodeRepository;
        EInvoiceType = eInvoiceTypeRepository;
        Countries = country;
        Currency = currency;
        State = state;
        TaxType = taxType;
        PaymentMode = paymentModeRepository;
        Address = address;
        UnitMeasurement = unitMeasurement;
        Buyers = buyerRepository;
        Invoices = invoiceRepository;
        InvoiceLineItems = invoiceLineItemRepository;
        DocumentSubmission = documentSubmission;
        RejectedDocument = rejectedDocument;
        DocumentDetail = documentDetail;
        ValidationStepResult = validationStepResult;
        InvoiceResponseError = invoiceResponseError;
        InvoiceLog = invoiceLog;
        InvoiceTracking = invoiceTracking;
        IDemoRequestUser = demoRequestUser;
        ContactUs = contactUs;
       
    }


    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task<bool> IsMSICCodeInUseAsync(int msicCodeId)
    {
        // 🔹 Check multiple tables where MSIC Code might be referenced
        bool isUsedInCompanies = await _context.Companies.AnyAsync(b => b.MSICCodeId == msicCodeId);

        // 🔹 Return true if the MSIC Code exists in any of the tables
        return isUsedInCompanies;
    }
    public async Task<bool> IsCompanyInUseAsync(int companyId)
    {
        bool isUsedInUserCompany = await _context.UserCompanies.AnyAsync(o => o.CompanyId == companyId);

        return isUsedInUserCompany;
    }
    public void Dispose()
    {
        _context.Dispose();
    }
}
