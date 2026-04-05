using System;
using System.Collections.Generic;
using System.Text;

namespace App.Core.Models
{
    public class Customer
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        public Customer()
        {
            Id = "C-" + Guid.NewGuid().ToString("N").Substring(0, 9);
        }
    }
}
