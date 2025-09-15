namespace TITan.Models.newblue
{

    public class FlightComponent
    {
        public string type { get; set; }
        public string details { get; set; }
        public Departure departure { get; set; }
        public Arrival arrival { get; set; }
        public List<string> remarks { get; set; }
        public string marketingCompany { get; set; }
        public string number { get; set; }
        public CabinType cabinType { get; set; }
        public IEnumerable<object> options { get; internal set; }
    }

}




