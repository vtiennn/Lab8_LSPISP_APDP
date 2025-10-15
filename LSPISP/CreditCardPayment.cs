using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class CreditCardPayment: IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            // Simulate credit card payment processing
            Console.WriteLine($"Processing credit card payment of {amount:C}");
        }
    }
}
