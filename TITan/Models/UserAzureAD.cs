using System.Security.Claims;

namespace TITan.Models
{
    public class UserAzureAD
    {
        public string user_name { get; set; }
        public string user_domain { get; set; }
        public string user_email { get; set; }

        /// <summary>
        /// Obtenga el nombre de usuario, el dominio de usuario y el correo electrónico del usuario de los reclamos de autenticación
        /// </summary>
        /// <param name="user">Claims Autenticacion</param>
        /// <returns>Azure AD</returns>
        public static UserAzureAD GetUserOnAzureAd(ClaimsPrincipal user)
        {
            var preferredUsernameClaim = user.Claims.FirstOrDefault(c => c.Type.Equals("preferred_username"));
            if (preferredUsernameClaim != null)
            {
                return new UserAzureAD
                {
                    user_name = user.Claims.FirstOrDefault(p => p.Type.Equals("name")).Value,
                    user_email = preferredUsernameClaim.Value,
                    user_domain = string.Format(@"cpiccr\{0}", preferredUsernameClaim.Value.Split('@')[0])
                };
            }
            return null; // O lanzar una excepción si se requiere el reclamo de nombre de usuario preferido
        }
    }



}
