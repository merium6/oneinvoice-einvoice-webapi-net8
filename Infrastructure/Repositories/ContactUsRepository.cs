using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    internal class ContactUsRepository : IContactUsRepository
    {
        private readonly EInvoiceDbContext _context;

        public ContactUsRepository(EInvoiceDbContext context)
        {
            _context = context;
        }

        public async Task Create(ContactUs contactUs)
        {
            await _context.ContactUs.AddAsync(contactUs);   
        }
    }
}
