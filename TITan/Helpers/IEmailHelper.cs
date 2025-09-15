
using TITan.Models;

namespace Elcano.Web.Helpers
{
    public interface IEmailHelper
    {
        Task SendEmailAsync(EmailConfiguration mailRequest, ReservaViewModel reservaViewModel, string localizador);
        //Task SendEmailCombinadoCircuito(EmailConfiguration mailRequest, string circuitoCombinado, string FullName, string telefono, string email, string adulto, string nino,
        //     string bebe, string origen, string destino, string dia, string mes, string ayo, string noches, string regimen, string categoria, string Comentario);

        Task SendEmailCrucero(EmailConfiguration mailRequest, string circuitoCombinado, string FullName, string telefono, string email, string adulto, string nino,
          string bebe, string origen, string destino, string dia, string mes, string ayo, string noches, string regimen, string categoria, string Comentario);
        Task SendEmaiMireserva(EmailConfiguration mailRequest, string LOC, string mensaje);
        Task SendEmaiTellamamos(EmailConfiguration mailRequest, string movil);
        Task SendEmaiCancelacionModificacion(EmailConfiguration mailRequest, string LOC, string ReservaId, string mensaje, string tipo);
    }
}