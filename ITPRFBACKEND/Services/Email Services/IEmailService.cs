namespace ITPRFBACKEND.Services.Email_Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false);
        Task SendEmailAsync(List<string> toEmails, string subject, string body, bool isHtml = false);
    }
}
