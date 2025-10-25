using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithoutYAGNI
{
    // Building support for payment methods we don't accept
    public abstract class PaymentProcessor
    {
        public abstract Task<PaymentResult> ProcessPaymentAsync(decimal amount);
        public abstract Task<RefundResult> RefundAsync(string transactionId);
        public abstract Task<bool> ValidatePaymentMethodAsync();
    }

    public class PaymentResult
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class RefundResult
    {
        public bool Success { get; set; }
        public string RefundId { get; set; }
    }
}
