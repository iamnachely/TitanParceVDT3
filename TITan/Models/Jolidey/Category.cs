namespace TITan.Models.Jolidey
{
    public class Category
    {
        public string categoryCode { get; set; }
        public string categoryName { get; set; }
        public string categoryDescription { get; set; }
        public List<SubcategoryList> subcategoryList { get; set; }
        public List<OptionTypeList> optionTypeList { get; set; }
    }
}