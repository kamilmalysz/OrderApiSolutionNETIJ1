using System.Runtime.InteropServices;

namespace OrderApi.Domain
{
    public class Order
    {
        public Guid Id { get; set; }

        public Guid CustomerId { get; set; }

        public DateTime CreatedAt { get; set; }

        public int Version { get; set; }

        public OrderStatus Status { get; set; }

        public IReadOnlyList<OrderItem> Items { get; set; } = [];

        public decimal TotalCost => Items.Sum(item => item.LineCost);



        private  Order(Guid id, Guid customerId, DateTime createdAt)
        {
            Id = id;
            CustomerId = customerId;
            CreatedAt = createdAt;
            Version = 1;
            Status = OrderStatus.Draft;
            //Items = [];
        }

        //metoda tworzaca

        public static Order Create(Guid id, Guid customerId)
        {
            return new Order(id, customerId, DateTime.Now);
        }


        private void Place()
        {
            if (Status != OrderStatus.Draft)
            {
                throw new InvalidOperationException();
            }
            Status = OrderStatus.Placed;
        }

        private void Pay()
        {
            if (Status != OrderStatus.Placed)
            {
                throw new InvalidOperationException();
            }
            Status = OrderStatus.Paid;
        }

        private void Ship()
        {
            if (Status != OrderStatus.Paid)
            {
                throw new InvalidOperationException();
            }
            Status = OrderStatus.Shipped;
        }

        private void Cancel()
        {
            if (Status != OrderStatus.Draft && Status != OrderStatus.Placed)
            {
                throw new InvalidOperationException();
            }
            Status = OrderStatus.Cancelled;
        }

        


        public void TransitionTo(OrderStatus targetStatus)
        {
            switch (targetStatus)
            {                
                case OrderStatus.Placed:
                    Place();
                    break;
                case OrderStatus.Paid:
                    Pay();
                    break;
                case OrderStatus.Shipped:
                    Ship();
                    break;
                case OrderStatus.Cancelled:
                    Cancel();
                    break;
                default:
                    throw new InvalidOperationException();
            }
        }


        //public enum OrderStatus
        //{
        //    Draft,
        //    Placed,
        //    Paid,
        //    Shipped,
        //    Cancelled

        //}
    }
}
