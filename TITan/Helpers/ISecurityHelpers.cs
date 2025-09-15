using Common.Data.Entities;
using System.Security.Claims;

namespace TITan.Helpers
{
    public interface ISecurityHelpers
    {
        List<Claim> LoadClaims(Usuario usuario, List<string> roles);
        Task SendValidationCode(Usuario usuario);
        Task SendValidationEmail(string link, string email);
    }
}