namespace TITan.Models.Jolidey
{
    public class BrandList
    {
        public string brandCode { get; set; }
        public string brandName { get; set; }
        public bool hasCategories { get; set; }
        public List<Category> categories { get; set; }
    }
}