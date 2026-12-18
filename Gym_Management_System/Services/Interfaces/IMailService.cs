using Gym_Management_System.MailHelpers;

namespace Gym_Management_System.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmail(Email email);
    }
}
