namespace TITan.Models.Jolidey
{
    public class OptionTypeList
    {
        public string optionTypeCode { get; set; }
        public string optionTypeName { get; set; }
        public List<PossibleServiceTypeList> possibleServiceTypeList { get; set; }
    }
}