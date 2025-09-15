using Order.Application.DTOs.OrderDTO;
using Order.Application.Interfaces;
using Order.Core.Entities;
using Order.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Order.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order.Core.Entities.Order> _orderRepository;
        private readonly IRepository<Customer> _customerRepository;

        public OrderService(IRepository<Order.Core.Entities.Order> orderRepository, IRepository<Customer> customerRepository)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return null;
            return new OrderDTO { Id = order.Id, OrderDate = order.OrderDate, TotalAmount = order.TotalAmount, CustomerId = order.CustomerId };
        }

        public async Task<IReadOnlyList<OrderDTO>> GetByCustomerAsync(int customerId)
        {
            var orders = await _orderRepository.FindAsync(o => o.CustomerId == customerId);
            return orders.Select(o => new OrderDTO { Id = o.Id, OrderDate = o.OrderDate, TotalAmount = o.TotalAmount, CustomerId = o.CustomerId }).ToList();
        }

        public async Task<OrderDTO> CreateAsync(CreateOrderDTO dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
            if (customer == null)
            {
                throw new System.InvalidOperationException("Customer not found");
            }
            if (dto.TotalAmount <= 0)
            {
                throw new System.InvalidOperationException("TotalAmount must be greater than 0");
            }

            var entity = new Order.Core.Entities.Order { CustomerId = dto.CustomerId, TotalAmount = dto.TotalAmount };
            await _orderRepository.AddAsync(entity);
            return new OrderDTO { Id = entity.Id, OrderDate = entity.OrderDate, TotalAmount = entity.TotalAmount, CustomerId = entity.CustomerId };
        }

        public async Task<bool> UpdateAsync(int id, CreateOrderDTO dto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return false;
            if (dto.TotalAmount <= 0)
            {
                throw new System.InvalidOperationException("TotalAmount must be greater than 0");
            }
            if (order.CustomerId != dto.CustomerId)
            {
                var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
                if (customer == null)
                {
                    throw new System.InvalidOperationException("Customer not found");
                }
                order.CustomerId = dto.CustomerId;
            }

            order.TotalAmount = dto.TotalAmount;
            await _orderRepository.UpdateAsync(order);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null) return false;
            await _orderRepository.DeleteAsync(order);
            return true;
        }
    }
}
