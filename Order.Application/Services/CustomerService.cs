using Order.Application.DTOs;
using Order.Application.Interfaces;
using Order.Core.Entities;
using Order.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Order.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;

        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<List<CustomerDTO>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return customers.Select(c => new CustomerDTO { Id = c.Id, Name = c.Name, Email = c.Email }).ToList();
        }

        public async Task<CustomerDTO?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return null;
            return new CustomerDTO { Id = customer.Id, Name = customer.Name, Email = customer.Email };
        }

        public async Task<CustomerDTO> CreateAsync(CreateCustomerDTO dto)
        {
            var existing = await _customerRepository.FindAsync(c => c.Email == dto.Email);
            if (existing.Any())
            {
                throw new System.InvalidOperationException("Email already exists");
            }

            var entity = new Customer { Name = dto.Name, Email = dto.Email };
            await _customerRepository.AddAsync(entity);
            return new CustomerDTO { Id = entity.Id, Name = entity.Name, Email = entity.Email };
        }

        public async Task<bool> UpdateAsync(int id, CreateCustomerDTO dto)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return false;

            customer.Name = dto.Name;
            if (!string.Equals(customer.Email, dto.Email, System.StringComparison.OrdinalIgnoreCase))
            {
                var emailExists = await _customerRepository.FindAsync(c => c.Email == dto.Email && c.Id != id);
                if (emailExists.Any())
                {
                    throw new System.InvalidOperationException("Email already exists");
                }
                customer.Email = dto.Email;
            }

            await _customerRepository.UpdateAsync(customer);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null) return false;
            await _customerRepository.DeleteAsync(customer);
            return true;
        }
    }
}
