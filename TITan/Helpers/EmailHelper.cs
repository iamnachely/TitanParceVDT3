
//using Common.Data.Entities;
//using Microsoft.AspNetCore.Identity;
//using System.Net;
//using System.Net.Mail;
//using TITan.Models;

//namespace TITan.Helpers
//{
//    public class EmailHelper : IEmailHelper
//    {
//        private readonly IHttpContextAccessor _httpContextAccessor;
//        private readonly IConfiguration _configuration;
//        private readonly UserManager<Usuario> _userManager;

//        public EmailHelper(IHttpContextAccessor httpContextAccessor, IConfiguration configuration,UserManager<Usuario> userManager)
//        {
//            _httpContextAccessor = httpContextAccessor;
//            _configuration = configuration;
//            _userManager = userManager;
//        }

//        //public async Task SendVerificationCodeAsync(Usuario usuario)
//        //{
           
//        //    var verificationCode = Guid.NewGuid().ToString();

//        //    // Almacenar código de verificación
//        //    usuario.SecurityStamp = verificationCode;
//        //    await _userManager.UpdateAsync(usuario);

            

//        //    await EnviarEmail(verificationCode, "Codigo de Verificacion", "luismiguelcabreragarcia@gmail.com", "Hola");
//        //}

//        public async Task<bool> VerifyCodeAsync(string userId, string code)
//        {
//            var userManager = _httpContextAccessor.HttpContext.RequestServices.GetService<UserManager<Usuario>>();

//            var user = await userManager.FindByIdAsync(userId);

//            if (user == null)
//            {
//                return false; // Usuario no encontrado
//            }

//            if (user.SecurityStamp != code)
//            {
//                return false; // Código de verificación incorrecto
//            }

//            // Código de verificación correcto, podemos considerar que el usuario ha sido verificado
//            return true;
//        }

//        public async Task EnviarEmail(string subject, string email, string body)
//        {

//            var emailConfig = _configuration.GetSection("Email").Get<EmailConfiguration>();

//            using (var client = new SmtpClient())
//            {
//                client.Host = emailConfig.SmtpServer;
//                client.Port = emailConfig.SmtpPort;
//                client.EnableSsl = true;
//                client.Credentials = new NetworkCredential(emailConfig.Sender, emailConfig.SmtpPassword);

//                var mailMessage = new MailMessage
//                {
//                    From = new MailAddress(emailConfig.Sender),
//                    To = { email },
//                    Subject = subject,
//                    Body = body,
//                    IsBodyHtml = true
//                };

//                await client.SendMailAsync(mailMessage);
//            }
//        }
//    }
//}
