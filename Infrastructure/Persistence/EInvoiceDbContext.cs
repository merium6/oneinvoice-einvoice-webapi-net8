using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Common;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Infrastructure.Persistence;

public class EInvoiceDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public EInvoiceDbContext(DbContextOptions<EInvoiceDbContext> options, IHttpContextAccessor httpContextAccessor)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    //public DbSet<ApplicationUserRole> UserRoles { get; set; }
    public DbSet<Menu> Menus { get; set; }
    public DbSet<SubMenu> SubMenus { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }
    public DbSet<MenuRole> MenuRoles { get; set; }
    public DbSet<Organization> Organizations { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<UserCompany> UserCompanies { get; set; }
    public DbSet<MSICCategory> MSICCategories { get; set; }
    public DbSet<MSICCode> MSICCodes { get; set; }
    public DbSet<ClassificationCode> ClassificationCodes { get; set; }
    public DbSet<EInvoiceType> EInvoiceTypes { get; set; }
    public DbSet<Country> Countries { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<CurrencyCode> CurrencyCodes { get; set; }
    public DbSet<TaxType> TaxTypes { get; set; }
    public DbSet<PaymentMode> PaymentModes { get; set; }
    public DbSet<Address> Addresses { get; set; }
    public DbSet<UnitMeasurement> UnitMeasurements { get; set; }
    public DbSet<Buyer> Buyers { get; set; }
    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<InvoiceLineItem> InvoiceLineItems { get; set; }
    public DbSet<DocumentDetail> DocumentDetails { get; set; }
    public DbSet<DocumentSubmission> DocumentSubmissions { get; set; }
    public DbSet<DocumentValidationResult> DocumentValidationResults { get; set; }
    public DbSet<RejectedDocument> RejectedDocuments { get; set; }
    public DbSet<ValidationStepResult> ValidationStepResults { get; set; }
    public DbSet<InvoiceResponseError> InvoiceResponseErrors { get; set; }
    public DbSet<InvoiceTracking> InvoiceTrackings { get; set; }
    public DbSet<DemoRequestUser> DemoRequestUsers { get; set; }
    public DbSet<ContactUs> ContactUs { get; set; }

    public DbSet<InvoiceLog> InvoiceLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(EInvoiceDbContext).Assembly);

        // Apply Query Filters for Soft Delete
        builder.Entity<Menu>().HasQueryFilter(m => !m.IsDeleted);
        builder.Entity<SubMenu>().HasQueryFilter(sm => !sm.IsDeleted);
        builder.Entity<Permission>().HasQueryFilter(p => !p.IsDeleted);
        builder.Entity<RolePermission>().HasQueryFilter(rp => !rp.IsDeleted);
        builder.Entity<MenuRole>().HasQueryFilter(mr => !mr.IsDeleted);
        //builder.Entity<Organization>().HasQueryFilter(o => !o.IsDeleted);
        //builder.Entity<Company>().HasQueryFilter(c => !c.IsDeleted);
        //    var deletedMenus = await _context.Menus
        //.IgnoreQueryFilters()
        //.Where(m => m.IsDeleted)
        //.ToListAsync();
    }
    public  override async  Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var userId = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";

        var entries = ChangeTracker.Entries<AuditableEntity>(); // Now includes ApplicationUser too

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
                entry.Entity.CreatedBy = userId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
                entry.Entity.UpdatedBy = userId;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }



}
