using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    // Payment method we don't currently support
    public class BankTransferProcessor : PaymentProcessor
    {
        public override async Task<PaymentResult> ProcessPaymentAsync(decimal amount)
        {
            // TODO: Implement bank transfer processing
            throw new NotImplementedException("Bank transfers not supported yet");
        }

        public override async Task<RefundResult> RefundAsync(string transactionId)
        {
            throw new NotImplementedException("Bank transfer refunds not supported yet");
        }

        public override async Task<bool> ValidatePaymentMethodAsync()
        {
            return await Task.FromResult(false);
        }
    }
}
