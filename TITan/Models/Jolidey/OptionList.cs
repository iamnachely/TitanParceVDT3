using Newtonsoft.Json;

namespace TITan.Models.Jolidey
{
    public class OptionList
    {
        [JsonProperty("@class")]
        public string @class { get; set; }
        public string optionName { get; set; }
        public string optionToken { get; set; }
        public List<SubcategoryList> subcategoryList { get; set; }
        public List<ComponentList> componentList { get; set; }
        public Price price { get; set; }
        public bool cancellable { get; set; }
        public string status { get; set; }
        public CombinationRules combinationRules { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public List<SegmentList> segmentList { get; set; }
    }
}