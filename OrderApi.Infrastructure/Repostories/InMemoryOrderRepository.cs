using OrderApi.Application.Contracts;
using OrderApi.Domain;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace OrderApi.Infrastructure.Repostories
{
    public class InMemoryOrderRepository : IOrderRepository
    {

        
        //private readonly ConcurrentDictionary<Guid,Order> _orders = new ConcurrentDictionary<Order>();
        private readonly ConcurrentDictionary<Guid,Order> _orders= new();

        public IReadOnlyList<Order> GetList()
        {
            return _orders.Values.ToList();
        }


        public Order? GetById(Guid id)
        {
            //Order order;
            return _orders.TryGetValue(id, out var order) ? order : null;
        }


        public Task<Order?> GetByIdAsync(Guid id)
        {
            //Order order;
            var tmp = _orders.TryGetValue(id, out var order);
            return Task.FromResult(tmp ? order : null);
        }


        public Task<IReadOnlyList<Order>> GetListAsync(CancellationToken ct = default)
        {
            //gdyby to bylo normalne repo to bysmy w tym miejscu laczyli sie do BD i pobierali z bd 
            return Task.FromResult<IReadOnlyList<Order>>( _orders.Values.ToList()); 
        }

        public void Add(Order order) 
        {
            if (!_orders.TryAdd(order.Id, order))
                throw new InvalidOperationException($"Order {order.Id} juz istnieje");

        }

        public Task AddAsync(Order order)
        {
            //if (_orders.TryAdd(order.Id, order))
            //    return Task.CompletedTask;
            //else
            //    throw new InvalidOperationException($"Order {order.Id} juz istnieje");

            if (!_orders.TryAdd(order.Id, order))
                throw new InvalidOperationException($"Order {order.Id} juz istnieje");


            return Task.CompletedTask;

        }


        public bool Delete(Guid id)
        {
            //Order order;
            return _orders.TryRemove(id, out _);
        }


        public Task DeleteAsync(Guid id)
        {
            //Order order;
             _orders.TryRemove(id, out _);
            return Task.CompletedTask;
        }

        public void Update(Order order)
        {
            _orders[order.Id] = order;
        }

        public Task UpdateAsync(Order order)
        {
            _orders[order.Id] = order;

            return Task.CompletedTask;
        }




        public string Test()
        {
            return "Test";
        }
    }

    //public class TMPClas : IOrderRepository
    //{
    //    public void Add(Order order)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Task AddAsync(Order order)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public IReadOnlyList<Order> GetList()
    //    {
    //        throw new NotImplementedException();
    //    }

    //    public Task<IReadOnlyList<Order>> GetListAsync(CancellationToken ct = default)
    //    {
    //        throw new NotImplementedException();
    //    }
    //    public string Test2()
    //    {
    //        return "Test2";
    //    }
    //}
}
