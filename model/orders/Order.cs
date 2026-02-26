using SiemensTakeHome.model.policies;
using System;
using System.Collections;

namespace SiemensTakeHome.model.orders
{
    public class Order : IOrder
    {

        private readonly int orderId;
        private readonly Customer client;
        private readonly Dictionary<int, OrderItem> orderItems;
        private readonly List<IPolicy> policies;


        internal Order(int orderId, Customer client,
        Dictionary<int, OrderItem> items,
        List<IPolicy> policies)
        {
            this.orderId = orderId;
            this.client = client;
            this.orderItems = items;
            this.policies = policies;
        }

        public decimal ComputeTotal()
        {
            decimal total = orderItems.Values
                .Sum(item => item.subTotal());

            foreach (var policy in policies)
            {
                total = policy.Apply(this, total);
            }

            return total;
        }

        public void AddOrderItem(OrderItem item)
        {
            if(orderItems.ContainsKey(item.OrderId))
            {
                OrderItem foundItem = orderItems[item.OrderId];
                orderItems[item.OrderId].ProductQuantity.Quantity += foundItem.ProductQuantity.Quantity;
            }else
            {
                orderItems.Add(item.OrderId, item);
            }
            
        }

        public int OrderId => orderId;
        public Customer Client => client;
        public IReadOnlyDictionary<int, OrderItem> OrderItems => orderItems;
    }
}
