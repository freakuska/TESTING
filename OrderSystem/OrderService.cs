using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystem
{
    public class OrderService
    {
        private readonly PaymentService _paymentService;

        public OrderService(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public Order CreateOrder(int orderId)
        {
            return new Order { Id = orderId };
        }

        public bool ProcessOrder(Order order, decimal balance)
        {
            if (order.Products.Count == 0)
            {
                return false; // заказ не может быть обработан без товаров
            }

            decimal totalPrice = order.GetTotalPrice();
            bool isPaymentSuccessful = _paymentService.ProcessPayment(totalPrice, balance);

            return isPaymentSuccessful;
        }
    }
}
