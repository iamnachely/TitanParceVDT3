using Newtonsoft.Json;

namespace TITan.Models.Jolidey
{
    public class ServiceOptionList
    {
        [JsonProperty("@class")]
        public string @class { get; set; }
        public string optionName { get; set; }
        public string optionToken { get; set; }
        public string status { get; set; }
        public List<SubcategoryList> subcategoryList { get; set; }
        public CombinationRules combinationRules { get; set; }
        public string passengerRequirement { get; set; }
        public ServicePrice servicePrice { get; set; }
        public List<ServicePassengerList> servicePassengerList { get; set; }
        public bool cancellable { get; set; }
    }
}