using System;
using System.Net.Mail;
using System.Threading.Tasks;

namespace YAGNIExamples.EmailNotification.WithYAGNI
{
    // Only email is needed right now
    public class EmailNotificationService
    {
        private readonly SmtpClient _smtpClient;

        public EmailNotificationService(string smtpHost, int smtpPort)
        {
            _smtpClient = new SmtpClient(smtpHost, smtpPort);
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MailMessage("noreply@company.com", toEmail)
            {
                Subject = subject,
                Body = body
            };

            await _smtpClient.SendMailAsync(message);
        }
    }
}
