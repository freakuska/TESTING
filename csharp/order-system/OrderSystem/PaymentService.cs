using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystem
{
    public class PaymentService
    {
        public bool ProcessPayment(decimal amount, decimal balance)
        {
            if (balance >= amount)
            {
                return true; // платеж успешен
            }
            return false; // недостаточно средств
        }
    }
}
