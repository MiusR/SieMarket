using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiemensTakeHome.model.orders
{
    interface IOrder
    {
        decimal ComputeTotal();
        void AddOrderItem(OrderItem item);
    }
}
