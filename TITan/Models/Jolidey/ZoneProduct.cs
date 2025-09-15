namespace TITan.Models.Jolidey
{
    public class ZoneProduct
    {
        public string productType { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public List<ReferencePriceList> referencePriceList { get; set; }
    }
}