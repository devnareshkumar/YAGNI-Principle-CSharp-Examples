using System;
using System.Threading.Tasks;

namespace YAGNIExamples.OrderProcessing.WithYAGNI
{
    // Current requirement: credit card payments only
    public class OrderProcessor
    {
        public async Task<bool> ProcessOrderAsync(Order order, CreditCardInfo cardInfo)
        {
            if (string.IsNullOrEmpty(cardInfo.CardNumber) || 
                string.IsNullOrEmpty(cardInfo.CVV))
            {
                return false;
            }

            var paymentGateway = new PaymentGatewayClient();
            var response = await paymentGateway.ChargeCardAsync(
                cardInfo.CardNumber, 
                cardInfo.CVV, 
                order.TotalAmount);

            if (response.IsSuccess)
            {
                order.Status = OrderStatus.Paid;
                order.PaymentDate = DateTime.UtcNow;
                order.TransactionId = response.TransactionId;
            }

            return response.IsSuccess;
        }
    }

    public class Order
    {
        public int Id { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime PaymentDate { get; set; }
        public string TransactionId { get; set; }
    }

    public class CreditCardInfo
    {
        public string CardNumber { get; set; }
        public string CVV { get; set; }
        public string ExpiryDate { get; set; }
    }

    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered
    }

    // Simple payment gateway client
    public class PaymentGatewayClient
    {
        public async Task<PaymentResponse> ChargeCardAsync(string cardNumber, string cvv, decimal amount)
        {
            // Simulate payment gateway call
            await Task.Delay(100); // Simulate network call

            return new PaymentResponse
            {
                IsSuccess = true,
                TransactionId = Guid.NewGuid().ToString()
            };
        }
    }

    public class PaymentResponse
    {
        public bool IsSuccess { get; set; }
        public string TransactionId { get; set; }
    }
}
