using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Identity.Services
{
    public interface ISeedDataService
    {
        Task SeedRolesAsync(IServiceProvider serviceProvider);
        Task SeedSuperAdminUserAsync(IServiceProvider serviceProvider);
    }
}
