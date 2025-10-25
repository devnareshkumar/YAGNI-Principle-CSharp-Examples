using System;
using System.Threading.Tasks;

namespace YAGNIExamples.EmailNotification.WithoutYAGNI
{
    // Anticipating multiple notification channels we don't use yet
    public class NotificationService
    {
        private IEmailProvider _emailProvider;
        private ISmsProvider _smsProvider;
        private IPushNotificationProvider _pushProvider;
        private INotificationQueue _queue;
        private INotificationLogger _logger;

        public NotificationService(
            IEmailProvider emailProvider,
            ISmsProvider smsProvider,
            IPushNotificationProvider pushProvider,
            INotificationQueue queue,
            INotificationLogger logger)
        {
            _emailProvider = emailProvider;
            _smsProvider = smsProvider;
            _pushProvider = pushProvider;
            _queue = queue;
            _logger = logger;
        }

        public async Task SendNotificationAsync(
            User user, 
            string message, 
            NotificationType type = NotificationType.Email,
            Priority priority = Priority.Normal,
            bool queueIfFailed = true,
            int retryCount = 3)
        {
            INotificationResult result = null;

            switch (type)
            {
                case NotificationType.Email:
                    result = await _emailProvider.SendAsync(user.Email, message);
                    break;
                case NotificationType.Sms:
                    result = await _smsProvider.SendAsync(user.Phone, message);
                    break;
                case NotificationType.Push:
                    result = await _pushProvider.SendAsync(user.DeviceToken, message);
                    break;
            }

            if (!result.Success && queueIfFailed)
            {
                await _queue.EnqueueAsync(user, message, type, retryCount);
            }

            await _logger.LogNotificationAsync(user.Id, type, result.Success);
        }
    }

    // Supporting interfaces and classes
    public interface IEmailProvider
    {
        Task<INotificationResult> SendAsync(string email, string message);
    }

    public interface ISmsProvider
    {
        Task<INotificationResult> SendAsync(string phone, string message);
    }

    public interface IPushNotificationProvider
    {
        Task<INotificationResult> SendAsync(string deviceToken, string message);
    }

    public interface INotificationQueue
    {
        Task EnqueueAsync(User user, string message, NotificationType type, int retryCount);
    }

    public interface INotificationLogger
    {
        Task LogNotificationAsync(int userId, NotificationType type, bool success);
    }

    public interface INotificationResult
    {
        bool Success { get; set; }
        string ErrorMessage { get; set; }
    }

    public enum NotificationType
    {
        Email,
        Sms,
        Push
    }

    public enum Priority
    {
        Low,
        Normal,
        High
    }

    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string DeviceToken { get; set; }
    }
}
