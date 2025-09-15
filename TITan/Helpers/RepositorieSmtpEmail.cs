using System.Net.Mail;
using System.Net;

namespace TITan.Helpers
{
    public class RepositorieSmtpEmail : IRepositorieSmtpEmail
    {
        private readonly string _email;
        private readonly string _password;
        private readonly int _port;
        private readonly bool _ssl;
        private readonly string _host;
        private readonly IConfiguration _configuration;

        public RepositorieSmtpEmail(IConfiguration configuration)
        {
            _configuration = configuration;

            _port = _configuration.GetValue<int>("Mensajeria:Port");
            _ssl = _configuration.GetValue<bool>("Mensajeria:EnableSsl");
            _email = _configuration["Mensajeria:User"];
            _password = _configuration["Mensajeria:Password"];
            _host = _configuration["Mensajeria:Host"];

        }

        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            //Credentials del servidor para enviar correos
            //var mail = "";
            //var password = "mwgosayduczluvwn";

            var client = new SmtpClient(_host)
            {
                Port = _port,
                Credentials = new NetworkCredential(_email, _password),
                EnableSsl = _ssl
            };

            client.UseDefaultCredentials = false;

            return client.SendMailAsync(
                new MailMessage(from: _email, to: email, subject, htmlMessage)
                {
                    IsBodyHtml = true
                }
            );
        }
    }
}
