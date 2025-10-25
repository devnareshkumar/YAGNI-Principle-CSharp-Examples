using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    // Payment method we don't currently support
    public class CryptocurrencyProcessor : PaymentProcessor
    {
        public override async Task<PaymentResult> ProcessPaymentAsync(decimal amount)
        {
            // TODO: Implement cryptocurrency processing
            throw new NotImplementedException("Cryptocurrency payments not supported yet");
        }

        public override async Task<RefundResult> RefundAsync(string transactionId)
        {
            throw new NotImplementedException("Cryptocurrency refunds not supported yet");
        }

        public override async Task<bool> ValidatePaymentMethodAsync()
        {
            return await Task.FromResult(false);
        }
    }
}
