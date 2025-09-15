
namespace TITan.Helpers
{
    public interface IRepositorieSmtpEmail
    {
        Task SendEmailAsync(string email, string subject, string htmlMessage);
    }
}