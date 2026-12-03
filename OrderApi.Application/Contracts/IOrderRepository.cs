using System;
using System.Collections.Generic;
using System.Text;
using OrderApi.Domain;

namespace OrderApi.Application.Contracts
{
    public interface IOrderRepository
    {
        IReadOnlyList<Order> GetList();
        Task<IReadOnlyList<Order>> GetListAsync(CancellationToken ct = default);

        Task AddAsync(Order order);

        void Add(Order order);

        Order? GetById(Guid id);

        Task<Order?> GetByIdAsync(Guid id);

        bool Delete(Guid id);
        Task DeleteAsync(Guid id);

        void Update(Order order);
        Task UpdateAsync(Order order);


    }
}
