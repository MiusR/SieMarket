using SiemensTakeHome.model;
using SiemensTakeHome.model.orders;
using SiemensTakeHome.repository;

namespace SiemensTakeHome.service
{
    public class OrderService
    {
        private OrderRepository repo;
        private static int _orderIdTracker = 0;
        public OrderService(OrderRepository repo)
        {
            this.repo = repo;
        }

        public OrderService() : this(new OrderRepository())
        { }

        public int addOrder(OrderBuilder order)
        {
            int id = repo.add(order.WithId(_orderIdTracker).Build());
            _orderIdTracker++;
            return id;
        }

        // Returns value found at key or throws RecordNotFoundException
        public Order getOrder(int key)
        {
            return repo.get(key);
        }

        public bool deleteOrder(int key)
        {
            return repo.delete(key);
        }

        public bool updateOrder(int key, Order order)
        {
            if (key != order.OrderId)
            {
                return false;
            }

            return repo.update(key, order);
        }

        /*
            Returns the name of the biggest known spender or an empty string if no such person exist.
            There are NO guarantees made if multiple customers are tied for first place in spending.
        */
        public string findBiggestSpender()
        {
            if (!repo.getValues().Any())
                return string.Empty;

            var topSpender = repo.getValues()
                .GroupBy(order => new { order.Client.CutomerId, order.Client.FirstName, order.Client.LastName})
                .Select(group => new
                {
                    CustomerName = $"{group.Key.FirstName} {group.Key.LastName}",
                    TotalSpent = group.Sum(order => order.ComputeTotal())
                })
                .OrderByDescending(result => result.TotalSpent)
                .FirstOrDefault();

            return topSpender?.CustomerName ?? string.Empty;
        }

         /*
            Returns the @top number of items ordered by total quanitity purchased.
         */
        public List<OrderItem> getTopPurchasedItems(int top)
        {
            if (!repo.getValues().Any())
                return new List<OrderItem>();

            var topItems = repo.getValues()
                .SelectMany(order => order.OrderItems.Values)
                .GroupBy(item => item.OrderId)
                .Select(group =>
                {
                    var referenceItem = group.First();
                    return new OrderItem(referenceItem.OrderId, 
                        referenceItem.ProductName, 
                        group.Sum(item => item.ProductQuantity.Quantity), 
                        referenceItem.UnitPrice.Price);
                })
                .OrderByDescending(result => result.ProductQuantity.Quantity)
                .Take(top)
                .ToList();

            return topItems;
        }


    }
}
