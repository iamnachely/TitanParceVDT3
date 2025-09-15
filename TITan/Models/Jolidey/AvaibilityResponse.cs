namespace TITan.Models.Jolidey
{
    public class AvaibilityResponse
    {
        public string echo { get; set; }
        public List<ProductList> productList { get; set; }
        public List<PassengerGroupList> passengerGroupList { get; set; }
        public SegmentList segmentList { get; set; }
        public BaggageFeeList baggageFeeList { get; set; }
        public PriceInfoList priceInfoList { get; set; }
    }
}