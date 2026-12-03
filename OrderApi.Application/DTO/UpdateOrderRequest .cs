using OrderApi.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderApi.Application.DTO
{
    //public class CreateOrderRequest
    //{
    //    Guid CustomerId { get; }
    //}


    public record UpdateOrderRequest(OrderStatus Status);
}
