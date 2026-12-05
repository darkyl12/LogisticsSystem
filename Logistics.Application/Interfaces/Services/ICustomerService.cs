using Logistics.Application.DTOs.Customers;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request, string identityUserId);
        Task<CustomerResponse?> GetCustomerByIdAsync(int id);
      

    }
}
