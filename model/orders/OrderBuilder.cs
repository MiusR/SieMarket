using SiemensTakeHome.model.orders;
using SiemensTakeHome.model.policies;
using SiemensTakeHome.model;

public class OrderBuilder
{
    private int orderId;
    private Customer client;
    private readonly Dictionary<int, OrderItem> items = new();
    private readonly List<IPolicy> policies = new();

    public OrderBuilder(Customer client)
    {
        this.client = client;
    }

    public OrderBuilder AddItem(OrderItem item)
    {
        if (items.ContainsKey(item.OrderId))
        {
            items[item.OrderId].ProductQuantity.Quantity += item.ProductQuantity.Quantity;
        }
        else
        {
            items.Add(item.OrderId, item);
        }

        return this;
    }

    public OrderBuilder AddPolicy(IPolicy policy)
    {
        policies.Add(policy);
        return this;
    }

    // Optional : is ignored if saved via service
    public OrderBuilder WithId(int id) 
    {
        this.orderId = id;
        return this;
    }

    public Order Build()
    {
        return new Order(orderId, client, items, policies);
    }
}