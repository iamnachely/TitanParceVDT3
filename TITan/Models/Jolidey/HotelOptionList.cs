using Newtonsoft.Json;

namespace TITan.Models.Jolidey
{
    public class HotelOptionList
    {
        [JsonProperty("@class")]
        public string @class { get; set; }
        public string optionToken { get; set; }
        public string description { get; set; }
        public string status { get; set; }
        public string contractCode { get; set; }
        public string contractName { get; set; }
        public string optionTypeCode { get; set; }
        public CombinationRules combinationRules { get; set; }
        public OptionPrice optionPrice { get; set; }
        public List<RoomList> roomList { get; set; }
        public bool cancellable { get; set; }
    }
}