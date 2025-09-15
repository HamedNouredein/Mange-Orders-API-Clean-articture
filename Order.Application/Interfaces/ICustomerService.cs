using Order.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDTO?> GetByIdAsync(int id);
        Task<List<CustomerDTO>> GetAllAsync();
        Task<CustomerDTO> CreateAsync(CreateCustomerDTO dto);
        Task<bool> UpdateAsync(int id, CreateCustomerDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
