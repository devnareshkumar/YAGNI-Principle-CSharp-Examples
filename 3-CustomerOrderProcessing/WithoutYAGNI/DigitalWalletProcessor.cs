using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    // Payment method we don't currently support
    public class DigitalWalletProcessor : PaymentProcessor
    {
        public override async Task<PaymentResult> ProcessPaymentAsync(decimal amount)
        {
            // TODO: Implement digital wallet processing
            throw new NotImplementedException("Digital wallet payments not supported yet");
        }

        public override async Task<RefundResult> RefundAsync(string transactionId)
        {
            throw new NotImplementedException("Digital wallet refunds not supported yet");
        }

        public override async Task<bool> ValidatePaymentMethodAsync()
        {
            return await Task.FromResult(false);
        }
    }
}
