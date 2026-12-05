using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Customers
{
    public class CustomerResponse
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
