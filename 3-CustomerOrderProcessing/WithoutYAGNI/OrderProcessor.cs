using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    public class OrderProcessor
    {
        private readonly Dictionary<string, PaymentProcessor> _processors;

        public OrderProcessor()
        {
            // Initializing processors we don't use yet
            _processors = new Dictionary<string, PaymentProcessor>
            {
                { "creditcard", new CreditCardProcessor() },
                { "crypto", new CryptocurrencyProcessor() },
                { "bank", new BankTransferProcessor() },
                { "wallet", new DigitalWalletProcessor() }
            };
        }

        public async Task<bool> ProcessOrderAsync(Order order, string paymentType)
        {
            if (!_processors.ContainsKey(paymentType))
                return false;

            var processor = _processors[paymentType];
            var result = await processor.ProcessPaymentAsync(order.TotalAmount);
            return result.Success;
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }
}
