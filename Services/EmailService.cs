using MimeKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Configuration;

namespace EventRegistrationSystem.Services
{
    public interface IEmailService
    {
        Task SendRegistrationConfirmationAsync(string toEmail, string eventName, string userName);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendRegistrationConfirmationAsync(string toEmail, string eventName, string userName)
        {
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_configuration["Email:FromEmail"]));
            email.To.Add(MailboxAddress.Parse(toEmail));
            email.Subject = "🎉 Event Registration Confirmed!";

            email.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <h2 style='color: #2c3e50;'>Registration Confirmed!</h2>
                        <p>Hello <strong>{userName}</strong>,</p>
                        <p>Your registration for <strong>{eventName}</strong> has been confirmed successfully!</p>
                        <div style='background-color: #f8f9fa; padding: 20px; border-radius: 5px; margin: 20px 0;'>
                            <h3 style='color: #27ae60; margin-top: 0;'>Event Details</h3>
                            <p><strong>Event:</strong> {eventName}</p>
                            <p><strong>Status:</strong> Confirmed</p>
                        </div>
                        <p>We look forward to seeing you there!</p>
                        <hr style='border: none; border-top: 1px solid #eee; margin: 20px 0;'>
                        <small style='color: #7f8c8d;'>This is an automated message, please do not reply.</small>
                    </div>"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(_configuration["Email:SmtpServer"], 587, false);
            await client.AuthenticateAsync(_configuration["Email:Username"], _configuration["Email:Password"]);
            await client.SendAsync(email);
            await client.DisconnectAsync(true);
        }
    }
}