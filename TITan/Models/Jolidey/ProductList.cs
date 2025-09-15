using Newtonsoft.Json;

namespace TITan.Models.Jolidey
{
    public class ProductList
    {
        [JsonProperty("@class")]
        public string @class { get; set; }
        public string productType { get; set; }
        public string productName { get; set; }
        public string productCode { get; set; }
        public string productDescription { get; set; }
        public string brandCode { get; set; }
        public List<OptionList> optionList { get; set; }
        public string productSubType { get; set; }
        public DateTime firstServiceDate { get; set; }
        public DateTime lastServiceDate { get; set; }
        public string transportType { get; set; }
        public string returnType { get; set; }
        public List<ItineraryList> itineraryList { get; set; }
        public string serviceTypeCode { get; set; }
        public string serviceTypeName { get; set; }
        public List<ServiceOptionList> serviceOptionList { get; set; }
        public string imageUrl { get; set; }
        public string address { get; set; }
        public string cityName { get; set; }
        public string categoryCode { get; set; }
        public string categoryName { get; set; }
        public string hotelDescription { get; set; }
        public List<MealPlanList> mealPlanList { get; set; }

       
    }
}