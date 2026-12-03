using System;
using System.Collections.Generic;
using System.Text;

namespace OrderApi.Domain
{
    public class OrderItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineCost => UnitPrice*Quantity;
    }
}
