using Logistics.Application.DTOs.Customers;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Features.CustomerFolderService
{
    public class CustomerService : ICustomerService
    {

        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request, string identityUserId) 
        {
            var existingCustomer = await _customerRepository.GetCustomerByEmailAsync(request.Email);
            if (existingCustomer != null)
            {
                throw new Exception("Customer with the same email already exists.");
            }

            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                IdentityUserId=identityUserId,
                PhoneNumber = request.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            await _customerRepository.AddCustomerAsync(customer);
            await _customerRepository.SaveChangesAsync();
            var response = new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                CreatedAt = customer.CreatedAt
            };  

            return response;  
        }

        public async Task<CustomerResponse?> GetCustomerByIdAsync(int id)
        {
            var customer =  await _customerRepository.GetCustomerByIdAsync(id);
            if(customer == null)
            {
                return null;

            }

            var response = new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                CreatedAt = customer.CreatedAt
            };
            return response;
        }
    }
}
