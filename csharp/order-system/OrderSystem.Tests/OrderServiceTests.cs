namespace OrderSystem.Tests
{
    [TestClass]
    public sealed class OrderServiceTests
    {
        private PaymentService _paymentService = new PaymentService();

        [TestMethod]
        public void Test_CreateOrder()
        {
            var orderService = new OrderService(_paymentService); 
            int orderId = 1;

            var order = orderService.CreateOrder(orderId);

            Assert.IsNotNull(order);
            Assert.AreEqual(orderId, order.Id);
        }

        [TestMethod]
        public void Test_ProcessOrder_WithProducts()
        {
            var orderService = new OrderService(_paymentService); 
            var order = new Order { Id = 1 };
            order.AddProduct(new Product(1, "Laptop", 1000));
            order.AddProduct(new Product(2, "Mouse", 50));

            bool result = orderService.ProcessOrder(order, 2000); 

            Assert.IsTrue(result);
        }
        [TestMethod]
        public void Test_ProcessOrder_WithoutProducts()
        {
            var orderService = new OrderService(_paymentService); 
            var order = new Order { Id = 1 };

            bool result = orderService.ProcessOrder(order, 100); 

            Assert.IsFalse(result);
        }

        [TestClass]
        public class PaymentServiceTests
        {
            [TestMethod]
            public void Test_Payment_Success()
            {
                var paymentService = new PaymentService();
                decimal amount = 100;
                decimal balance = 200;

                bool result = paymentService.ProcessPayment(amount, balance);

                Assert.IsTrue(result);
            }

            [TestMethod]
            public void Test_Payment_Failure()
            {
                var paymentService = new PaymentService();
                decimal amount = 300;
                decimal balance = 200;

                bool result = paymentService.ProcessPayment(amount, balance);

                Assert.IsFalse(result);
            }
        }
    }
}
