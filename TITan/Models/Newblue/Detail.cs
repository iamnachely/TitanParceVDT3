namespace TITan.Models.newblue
{

    public class Detail
    {
        public string type { get; set; }
        public string details { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public List<Remark> remarks { get; set; }
        public string lodgingType { get; set; }
        public string category { get; set; }
        public string image { get; set; }
        public Address address { get; set; }
        public Departure departure { get; set; }
        public Arrival arrival { get; set; }
        public string marketingCompany { get; set; }
        public string number { get; set; }
        public CabinType cabinType { get; set; }
        public int? quantity { get; set; }
        public string baggageType { get; set; }
        public double commissionablePrice { get; set; }
        public double? nonCommissionablePrice { get; set; }
    }
}