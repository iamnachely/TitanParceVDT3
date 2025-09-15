using TITan.Models.Jolidey;

namespace TITan.Helpers
{
    public interface IJolideyApiRepository
    {
        Task<ResponseAvailability> GetAvailability(string brandCode, string categoryCode, string destinationCode, DateTime fecha, string locale, string origen, int noches);
    }
}