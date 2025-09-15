using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Serilog;
using System.Net;
using TITan.Models.Jolidey;

namespace TITan.Helpers
{
    public class JolideyApiRepository : IJolideyApiRepository
    {
        private readonly JolideySettings _jolideySettings;

        public JolideyApiRepository(IOptions<JolideySettings> jolideyOptions)
        {
            _jolideySettings = jolideyOptions.Value;

        }

        public async Task<ResponseAvailability> GetAvailability(string brandCode, string categoryCode, string destinationCode, DateTime fecha, String locale, string origen, int noches)
        {
            try
            {
                //Log.Warning($"fecha {fecha}");
                //ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;

                // Crear una instancia de HttpClient
                using (var httpClient = new HttpClient())
                {
                    // Crear una instancia de MiObjeto
                    var availability = new RequestAvailability
                    {
                        locale = locale,
                        echo = "DummyEchoToken",
                        authentication = new Authentication
                        {
                            password = _jolideySettings.Password,
                            user = _jolideySettings.User
                        },
                        categoryCode = categoryCode,
                        brandCodeList = new List<string> { brandCode },
                        destinationCode = destinationCode,
                        destinationType = "COMMERCIAL_DESTINATION",
                        fromDate = Convert.ToDateTime(fecha),
                        //fromDate = fecha,
                        numberOfNights = noches,
                        productType = "PACKAGE",
                        maxWaitTime = "80000",
                        iataOrigin = origen,
                        passengerGroupList = new List<PassengerGroupList>() { new PassengerGroupList { groupId = "0", passengerList = new List<PassengerList>() { new PassengerList { age = 25, passengerId = 0 }, new PassengerList { age = 25, passengerId = 1 } } } }

                    };

                   // Log.Warning($"availability fecha {availability.fromDate}");

                    httpClient.BaseAddress = new Uri($"{_jolideySettings.Url}/availability");
                    var respuesta = await httpClient.PostAsJsonAsync($"{_jolideySettings.Url}/availability", availability);
                    Log.Warning("Enviamos la respuesta");
                    if (respuesta.IsSuccessStatusCode)
                    {
                        //Log.Warning("La respuesta es True");
                        // Leer la respuesta
                        string responseContent = await respuesta.Content.ReadAsStringAsync();
                       // Log.Warning($"{responseContent}");
                        var resultados = JsonConvert.DeserializeObject<ResponseAvailability>(responseContent);
                        //Log.Warning($"el resultado se convirtio");
                        return resultados;
                    }
                    else
                    {
                       // Log.Warning("La respuesta es false");
                        return new ResponseAvailability();
                    }
                }
            }
            catch (Exception ex)
            {

                Log.Error("--------------------------Error en el aviability----------------------");
                Log.Error($"Error {ex.Message}");
                //Log.Error($"Error {ex.InnerException.Message}");
                //Log.Error($"Error {ex.InnerException.InnerException.Message}");
                return new ResponseAvailability();
                
            }

        }
    }
}
