using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Identity;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Repositories;
using Application.Abstractions;
using Infrastructure.Authentication;
using Application.Abstractions.ThirdParty.LhdnService;
using Infrastructure.ThirdParty.LhdnService;
using Application.Common.Interfaces;
using Infrastructure.Services;
namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Use SQL Server instead of MySQL
        services.AddDbContext<EInvoiceDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("EInvoiceDbConnection")));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            // Configure identity options if needed, e.g., password policies
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.SignIn.RequireConfirmedEmail = true;
        })
            .AddEntityFrameworkStores<EInvoiceDbContext>()
            .AddDefaultTokenProviders();
        

        services.AddScoped<IMenuRepository, MenuRepository>();
        services.AddScoped<ISubMenuRepository, SubMenuRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IApplicationRoleRepository, ApplicationRoleRepository>();
        services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
        services.AddScoped<IMenuRoleRepository, MenuRoleRepository>();
        services.AddScoped<IMSICCategoryRepository, MSICCategoryRepository>();
        services.AddScoped<IMSICCodeRepository, MSICCodeRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IUserCompanyRepository, UserCompanyRepository>();
        services.AddScoped<IApplicationUserRoleRepository, ApplicationUserRoleRepository>();
        services.AddScoped<IClassificationCodeRepository, ClassificationCodeRepository>();
        services.AddScoped<IEInvoiceTypeRepository, EInvoiceTypeRepository>();
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IStateRepository, StateRepository>();
        services.AddScoped<ITaxTypeRepository, TaxTypeRepository>();
        services.AddScoped<IPaymentModeRepository, PaymentModeRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<IUnitMeasurementRepository, UnitMeasurementRepository>();
        services.AddScoped<IBuyerRepository, BuyerRepository>();  
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IInvoiceLineItemRepository, InvoiceLineItemRepository>();  
        services.AddScoped<IDocumentSubmissionRepository, DocumentSubmissionRepository>();  
        services.AddScoped<IRejectedDocumentRepository, RejectedDocumentRepository>();
        services.AddScoped<IDocumentDetailRepository, DocumentDetailRepository>();
        services.AddScoped<IValidationStepResultRepository, ValidationStepResultRepository>();
        services.AddScoped<IInvoiceResponseErrorRepository, InvoiceResponseErrorRepository>();
        services.AddScoped<IInvoiceTrackingRepository, InvoiceTrackingRepository>();
        services.AddScoped<IDemoRequestUserRepository, DemoRequestUserRepository>();
        services.AddScoped<IDocumentSyncService, DocumentSyncService>();
        services.AddScoped<IInvoiceService, InvoiceService>();

        services.AddScoped<IInvoiceLogRepository, InvoiceLogRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>(); // 👈 Register UoW

        services.AddScoped<ISeedDataService, SeedDataService>(); // Custom seeder service
        services.AddScoped<IJwtProvider, JwtProvider>();

        services.AddHttpClient<ILhdnService, LhdnService>();
        services.AddScoped<IQrCodeService, QrCodeService>();
        services.AddScoped<ISendEmail, SendEmail>();
        services.AddScoped<IPdfTemplate, PdfTemplate>();
        services.AddScoped<IDemoRequestUserRepository, DemoRequestUserRepository>();
        services.AddScoped<IContactUsRepository, ContactUsRepository>();

        services.AddHostedService<DocumentSyncJobService>();
        return services;
    }
}
