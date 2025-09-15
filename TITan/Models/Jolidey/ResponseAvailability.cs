namespace TITan.Models.Jolidey
{
    public class ResponseAvailability
    {
        public string echo { get; set; }
        public List<ProductList> productList { get; set; }
        public List<PassengerGroupList> passengerGroupList { get; set; }
        public Dictionary<string, SegmentList> segmentList { get; set; }
        public BaggageFeeList baggageFeeList { get; set; }
        public PriceInfoList priceInfoList { get; set; }
    }
}