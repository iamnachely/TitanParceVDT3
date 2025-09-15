namespace TITan.Models.Jolidey
{
    public class RequestAvailability
    {
        public string locale { get; set; } = "es_ES";
        public string echo { get; set; } = "DummyEchoToken";
        public Authentication authentication { get; set; }
        public string categoryCode { get; set; }
        public List<string> brandCodeList { get; set; }
        public string destinationCode { get; set; }
        public string destinationType { get; set; }
        public DateTime fromDate { get; set; }
        public int numberOfNights { get; set; }
        public string productType { get; set; }
        public string maxWaitTime { get; set; }
        public string iataOrigin { get; set; }
        public List<PassengerGroupList> passengerGroupList { get; set; }



    }
}