using ITPRFBACKEND.Models;
// Services/EmailService.cs
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace ITPRFBACKEND.Services.Email_Services
{

    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false)
        {
            await SendEmailAsync(new List<string> { toEmail }, subject, body, isHtml);
        }

        public async Task SendEmailAsync(List<string> toEmails, string subject, string body, bool isHtml = false)
        {
            var message = new MimeMessage();

            // Set sender
            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));

            // Set recipients
            foreach (var email in toEmails)
                message.To.Add(MailboxAddress.Parse(email));

            // Set subject and body
            message.Subject = subject;
            message.Body = new TextPart(isHtml ? "html" : "plain") { Text = body };

            // Send email
            using var client = new SmtpClient();

            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                _settings.EnableSSL ? SecureSocketOptions.StartTls : SecureSocketOptions.None
            );

            await client.AuthenticateAsync(_settings.Username, _settings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}
