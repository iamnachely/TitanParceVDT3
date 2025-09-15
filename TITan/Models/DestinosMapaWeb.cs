namespace TITan.Models
{
    public class DestinosMapaWeb
    {
        // Diccionario que mapea destinos normalizados (en minúsculas) a IDs de contenedores
        private static readonly Dictionary<string, string> _destinosContenedor = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Destinos del Caribe
            { "punta cana", "caribe" },
            { "cancún", "caribe" },
            { "cancun", "caribe" },
            { "riviera maya", "caribe" },
            { "la habana", "caribe" },
            { "puerto plata", "caribe" },
            { "la romana", "caribe" },
            { "trinidad", "caribe" },
            { "varadero", "caribe" },
            { "havana", "caribe" },
            { "montego bay", "caribe" },
            { "nassau", "caribe" },
            { "santo domingo", "caribe" },
            { "kingston", "caribe" },
            { "barbados", "caribe" },
            { "curaçao", "caribe" },
            { "curacao", "caribe" },
            { "aruba", "caribe" },
            { "st. maarten", "caribe" },
            { "sint maarten", "caribe" },
            { "san martin", "caribe" },
            { "san martín", "caribe" },
            { "guadalupe", "caribe" },
            { "martinica", "caribe" },
            { "tortola", "caribe" },
            { "st. lucia", "caribe" },
            { "costa mujeres", "caribe" },
            { "cayo santa maria ", "caribe" },
            { "cayo santa maría ", "caribe" },
            { "Samaná", "caribe" },
            { "Samana", "caribe" },

            // Destinos de Islas
            { "tenerife", "islas" },
            { "gran canaria", "islas" },
            { "mallorca", "islas" },
            { "ibiza", "islas" },
            { "menorca", "islas" },
            { "lanzarote", "islas" },
            { "formentera", "islas" },
        
            // Destinos de África/Asia
            { "isla de sal", "africa / asia / europa" },
            { "boa vista (isla)", "africa / asia / europa" },
            { "boa vista", "africa / asia / europa" },
            { "isla mauricio", "africa / asia / europa" },
            { "male", "africa / asia / europa" },
            { "saidia", "africa / asia / europa" },
            { "djerba", "africa / asia / europa" },
            { "zanzíbar", "africa / asia / europa" },
            { "zanzibar", "africa / asia / europa" },
            { "dubái", "africa / asia / europa" },
            { "dubai", "africa / asia / europa" },
            { "abú dabi", "africa / asia / europa" },
            { "abu dabi", "africa / asia / europa" },
            { "el cairo", "africa / asia / europa" },
            { "nairobi", "africa / asia / europa" },
            { "delhi", "africa / asia / europa" },
            { "bangkok", "africa / asia / europa" },
            { "bali", "africa / asia / europa" },
            { "phuket", "africa / asia / europa" },
            { "singapur", "africa / asia / europa" },
            { "tokio", "africa / asia / europa" },
            { "pekín", "africa / asia / europa" },
            { "pekin", "africa / asia / europa" },
            { "túnez", "africa / asia / europa" },
            { "tunez", "africa / asia / europa" },
            { "saly", "africa / asia / europa" },
            { "agadir", "africa / asia / europa" },
            { "casablanca", "africa / asia / europa" },
            { "marrakech", "africa / asia / europa" },
            { "rabat", "africa / asia / europa" },
            { "tánger", "africa / asia / europa" },
            { "tanger", "africa / asia / europa" },
            { "albania", "africa / asia / europa" },

            // Destinos de Europa
            { "azores", "africa / asia / europa" },
            { "madeira", "africa / asia / europa" },
            { "sicilia", "africa / asia / europa" },
            { "sardinia", "africa / asia / europa" },
            { "creta", "africa / asia / europa" },
            { "corfú", "africa / asia / europa" },
            { "chipre", "africa / asia / europa" },
            { "estambul", "africa / asia / europa" },
            { "palermo", "africa / asia / europa" },
            { "roma", "africa / asia / europa" },
            { "venecia", "africa / asia / europa" },
            { "lisboa", "africa / asia / europa" },
            { "oporto", "africa / asia / europa" },
            { "malta", "africa / asia / europa" },
            { "atenas", "africa / asia / europa" },
            { "mykonos", "africa / asia / europa" },
            { "santorini", "africa / asia / europa" },
            { "costa mar negro", "africa / asia / europa" },
        };

        /// <summary>
        /// Obtiene el ID del contenedor asociado a un destino
        /// </summary>
        /// <param name="nombreDestino">Nombre del destino</param>
        /// <returns>ID del contenedor o una cadena vacía si no se encuentra</returns>
        public static string ObtenerContenedor(string nombreDestino)
        {
            if (string.IsNullOrWhiteSpace(nombreDestino))
                return string.Empty;

            // Normalizar el nombre y buscar en el diccionario (ignorando mayúsculas/minúsculas)
            if (_destinosContenedor.TryGetValue(nombreDestino.Trim(), out string idContenedor))
                return idContenedor;

            return string.Empty; // Si no encuentra correspondencia, devuelve cadena vacía
        }
    }
}
