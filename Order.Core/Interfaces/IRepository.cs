using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Order.Core.Interfaces
{
    public interface IRepository<Order> where Order : class
    {
        Task<Order?> GetByIdAsync(int id);
        Task<IReadOnlyList<Order>> GetAllAsync();
        Task<IReadOnlyList<Order>> FindAsync(Expression<Func<Order, bool>> predicate);
        Task<Order> AddAsync(Order entity);
        Task UpdateAsync(Order entity);
        Task DeleteAsync(Order entity);
        Task<bool> SaveChangesAsync();
    }
}
