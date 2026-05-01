using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMenuRepository Menus { get; }
    ISubMenuRepository SubMenus { get; }
    IPermissionRepository Permissions { get; }
    IOrganizationRepository Organizations { get; }
    ICompanyRepository Companies { get; }
    IApplicationRoleRepository Roles { get; }
    IApplicationUserRepository Users { get; }
    IMenuRoleRepository MenuRoles { get; }
    IMSICCategoryRepository MSICCategories { get; }
    IMSICCodeRepository MSICCodes { get; }
    IRolePermissionRepository RolePermissions { get; }
    IUserCompanyRepository UserCompanies { get; }
    IApplicationUserRoleRepository UserRoles { get; }
    IClassificationCodeRepository ClassificationCode { get; }
    IEInvoiceTypeRepository EInvoiceType { get; }
    ICountryRepository Countries { get; }
    ICurrencyRepository Currency { get; }
    IStateRepository State { get; }
    ITaxTypeRepository TaxType { get; }
    IPaymentModeRepository PaymentMode { get; }
    IAddressRepository Address { get; }
    IUnitMeasurementRepository UnitMeasurement { get; }
    IBuyerRepository Buyers { get; }  
    IInvoiceRepository Invoices { get; } 
    IInvoiceLineItemRepository InvoiceLineItems { get; } 
    IDocumentSubmissionRepository DocumentSubmission { get; }
    IRejectedDocumentRepository RejectedDocument { get; }
    IDocumentDetailRepository DocumentDetail { get; }
    IValidationStepResultRepository ValidationStepResult { get; }
    IInvoiceResponseErrorRepository InvoiceResponseError { get; }
    IInvoiceLogRepository InvoiceLog { get; }
    IInvoiceTrackingRepository InvoiceTracking { get; }
    IDemoRequestUserRepository IDemoRequestUser { get; }
    IContactUsRepository ContactUs { get; }
    Task<int> SaveChangesAsync();
    Task<bool> IsMSICCodeInUseAsync(int msicCodeId);
    Task<bool> IsCompanyInUseAsync(int companyId);
   
}