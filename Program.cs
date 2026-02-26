using SiemensTakeHome.model;
using SiemensTakeHome.model.orders;
using SiemensTakeHome.service;

namespace SiemensTakeHome
{   

    // 2.1 are found in model folder / namespace
    // 2.2 is the ComputeTotal function from inside the model/orders/Order.cs
    // 2.3 and 2.4 are inside service/OrderService.cs
    class App
    {
        const decimal MAX_TRESHOLD = 500;
        const decimal DISCOUNT_PERCENTAGE = 0.1m;

        // TODO : add maybe a gui so the customer can interact with the app, when university isn't trying to kill you with assignments
        static void Main(string[] args)
        {
          

            Customer testCustomer1 = new Customer(1, "Mihai", "Ratiu", "ratiumihaic@gmail.com");
            Customer testCustomer2 = new Customer(2, "Florin", "Portocala", "florinportocala@gmail.com");
            Customer testCustomer3 = new Customer(3, "Ionut", "Pascal", "ion_pas@gmail.com");
            OrderService service = new OrderService();
           
            // Compute total ---------------------

            Order simpleOrderDiscount = genericOrderBuilder(testCustomer1).Build();

            Console.WriteLine("Simple order value WITH discount : " + simpleOrderDiscount.ComputeTotal());

            Order simpleOrderNoDiscount = new OrderBuilder(testCustomer2)
               .AddItem(new OrderItem(1, "Wooden Broom", 1, 5))
               .AddItem(new OrderItem(2, "T-Shirt", 3, 10))
               .AddItem(new OrderItem(1, "Wooden Broom", 999, 5))
               .AddItem(new OrderItem(3, "Internship", 1, 1))
               .Build();

            Console.WriteLine("Simple order value WITHOUT discount : " + simpleOrderNoDiscount.ComputeTotal() + "\n");


            // Most money spent ---------------------

            service.addOrder(genericOrderBuilder(testCustomer3));

            service.addOrder(genericOrderBuilder(testCustomer2));
            service.addOrder(genericOrderBuilder(testCustomer2));
            
            service.addOrder(genericOrderBuilder(testCustomer1));

            Console.WriteLine("The biggest spender is : " + service.findBiggestSpender() + "\n");

            // Top 3 popular products ---------------------

            Console.WriteLine("Top 3 popular products : ");
            int place = 1;
            foreach (var product in service.getTopPurchasedItems(3))
            {
                Console.WriteLine(place + ". " + product.ProductName + " -> " + product.ProductQuantity.Quantity);
                place++;
            }

        }

        static OrderBuilder genericOrderBuilder(Customer customer)
        {
            return new OrderBuilder(customer)
               .AddItem(new OrderItem(1, "Wooden Broom", 1, 5))
               .AddItem(new OrderItem(2, "T-Shirt", 3, 10))
               .AddItem(new OrderItem(1, "Wooden Broom", 999, 5))
               .AddItem(new OrderItem(3, "Internship", 1, 1))
               .AddPolicy(new ThresholdDiscountPolicy(MAX_TRESHOLD, DISCOUNT_PERCENTAGE));
        }
    }
}