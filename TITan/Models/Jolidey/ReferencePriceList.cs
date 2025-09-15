namespace TITan.Models.Jolidey
{
    public class ReferencePriceList
    {
        public string iataOrigin { get; set; }
        public DateTime fromDate { get; set; }
        public int numberOfNights { get; set; }
        public string currencyCode { get; set; }
        public double referencePricePerPassenger { get; set; }
        public double noComissionableAmount { get; set; }
    }
}