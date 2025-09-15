using Order.Application.DTOs.OrderDTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Order.Application.Interfaces
{
    public interface IOrderService
    {
        Task<OrderDTO?> GetByIdAsync(int id);
        Task<IReadOnlyList<OrderDTO>> GetByCustomerAsync(int customerId);
        Task<OrderDTO> CreateAsync(CreateOrderDTO dto);
        Task<bool> UpdateAsync(int id, CreateOrderDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
