using Gym_Management_System.MailHelpers;
using Gym_Management_System.Services.Interfaces;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Net.Smtp;

namespace Gym_Management_System.Services.Classes
{
    public class MailService : IMailService
    {

        private readonly MailSettings _mailSettings;
        public MailService(IOptions<MailSettings>options)
        {
            _mailSettings = options.Value;
        }
        public async Task SendEmail(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress(_mailSettings.DisplayName,_mailSettings.Email));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_mailSettings.Host, _mailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(_mailSettings.Email, _mailSettings.Password);
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
