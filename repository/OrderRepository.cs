using SiemensTakeHome.model;
using SiemensTakeHome.model.orders;
using SiemensTakeHome.repository.exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiemensTakeHome.repository
{
    public class OrderRepository : IRepository<int, Order>
    {
        private Dictionary<int, Order> cachedOrder;

        public OrderRepository() : this(new Dictionary<int, Order>()) { }

        public OrderRepository(Dictionary<int, Order> preset)
        {
            cachedOrder = preset;
        }

        public int add(Order newVal)
        {
            if (cachedOrder.ContainsKey(newVal.OrderId))
            {
                throw new InvalidIndexException($"Index {newVal.OrderId} already exists.");
            }

            cachedOrder.Add(newVal.OrderId, newVal);
            return newVal.OrderId;
        }

        public bool delete(int key)
        {
            return cachedOrder.Remove(key);
        }

        public Order get(int key)
        {
            if (!cachedOrder.ContainsKey(key))
            {
                throw new RecordNotFoundException($"Index {key} does not exist.");
            }
            return cachedOrder[key];
        }

        public IReadOnlyList<Order> getValues()
        {
            return cachedOrder.Values.ToList();
        }

        public bool update(int key, Order newVal)
        {
            if (!cachedOrder.Remove(key))
            {
                return false;
            }

            add(newVal);

            return true;
        }
    }
}
