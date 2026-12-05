using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Entities;
using Logistics.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Logistics.Infrastructure.Persistence;
namespace Logistics.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;
        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddCustomerAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
            
        }

        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            return  await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Customer?> GetCustomerByIdentityUserIdAsync(string identityid)
        {
            return await _context.Customers.FirstOrDefaultAsync(c => c.IdentityUserId == identityid);
        }

    

        public  async Task SaveChangesAsync()
        {   
            await _context.SaveChangesAsync();
        }
    }
}
