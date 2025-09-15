using Common.Data.Entities;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace TITan.Helpers
{
    public class SecurityHelpers 
    {

        private readonly IMemoryCache _cache;
        private readonly IRepositorieSmtpEmail _repositorieSmtpEmail;
        private readonly IConfiguration _configuration;

        //Constructor
        public SecurityHelpers(IMemoryCache cache, IRepositorieSmtpEmail repositorieSmtpEmail, IConfiguration configuration)
        {
            _cache = cache;
            _repositorieSmtpEmail = repositorieSmtpEmail;
            _configuration = configuration;
        }

        //Este metodo envia un codigo de validacion al correo del usuario para el 2FA
       
        //Este metodo arma una lista de Claims para el usuario
        public List<Claim> LoadClaims(Usuario usuario, List<string> roles)
        {
            var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.CodigoUsuario.ToString()),
                    new Claim(ClaimTypes.Name, usuario.UserName),
                    new Claim(ClaimTypes.Email, usuario.Email),

                };
            foreach (var rol in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, rol));
            }

            return claims;
        }
    }
}

