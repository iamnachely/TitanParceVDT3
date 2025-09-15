using Newtonsoft.Json;

namespace TITan.Models.newblue
{

    public class Availability
    {
        public string productCode { get; set; }
        public string productName { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public List<object> remarks { get; set; }
        public List<Component> components { get; set; }
    }
}