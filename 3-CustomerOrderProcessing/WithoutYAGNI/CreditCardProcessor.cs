using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public override async Task<PaymentResult> ProcessPaymentAsync(decimal amount)
        {
            // Credit card processing logic
            return await Task.FromResult(new PaymentResult 
            { 
                Success = true,
                TransactionId = Guid.NewGuid().ToString()
            });
        }

        public override async Task<RefundResult> RefundAsync(string transactionId)
        {
            // Refund logic not currently needed but implemented anyway
            return await Task.FromResult(new RefundResult 
            { 
                Success = true,
                RefundId = Guid.NewGuid().ToString()
            });
        }

        public override async Task<bool> ValidatePaymentMethodAsync()
        {
            return await Task.FromResult(true);
        }
    }
}
