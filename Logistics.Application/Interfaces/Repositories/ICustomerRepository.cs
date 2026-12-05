using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Application.DTOs.Customers;
using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces.Repositories
{
    public interface ICustomerRepository
    {

        Task<Customer?> GetCustomerByIdentityUserIdAsync(string identityid);
        Task<Customer?> GetCustomerByIdAsync(int id);
        Task<Customer?> GetCustomerByEmailAsync(string email);
        Task AddCustomerAsync(Customer customer);
        Task SaveChangesAsync();
    }
}
