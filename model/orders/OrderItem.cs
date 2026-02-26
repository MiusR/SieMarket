
using SiemensTakeHome.model.exceptions;

namespace SiemensTakeHome.model
{
    public class OrderItem
    {
        private int orderId;
        private string productName;
        private ProductQuantity productQuantity;
        private UnitPrice unitPrice;

        public OrderItem(int orderId, string productName, int quantity, decimal unitPrice)
        {
            this.orderId = orderId;
            this.productName = productName;
            this.productQuantity = new ProductQuantity(quantity);
            this.unitPrice = new UnitPrice(unitPrice);
        }

        public decimal subTotal()
        {
            return unitPrice.Price * productQuantity.Quantity;
        }

        public string ProductName
        {
            get { return productName; }
        }

        public ProductQuantity ProductQuantity
        {
            get { return productQuantity; }

        }

        public UnitPrice UnitPrice
        {
            get { return unitPrice; }
        }

        public int OrderId
        {
            get { return orderId; }
        }
    }


    public class ProductQuantity
    {
        private int quantity;
        public ProductQuantity(int quantity) {
            if(quantity <= 0)
            {
                throw new InvalidArgumentException("Order quantity must be > 0");
            }
            this.quantity = quantity;
        }

        public int Quantity
        {
            get { return quantity; }
            set {
                if (value <= 0)
                {
                    throw new InvalidArgumentException("Order quantity must be > 0");
                }
                this.quantity = value;
            }
        }
    }


    public class UnitPrice
    {
        private readonly decimal price;
        public UnitPrice(decimal price)
        {
            if (price <= 0.0m)
            {
                throw new InvalidArgumentException("Order unit price must be > 0");
            }
            this.price = price;
        }

        public decimal Price
        {
            get { return price; }
        }
    }
}
