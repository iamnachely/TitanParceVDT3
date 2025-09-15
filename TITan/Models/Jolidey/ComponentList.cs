namespace TITan.Models.Jolidey
{
    public class ComponentList
    {
        public string componentCode { get; set; }
        public string componentType { get; set; }
        public bool mandatory { get; set; }
        public string selectionType { get; set; }
        public List<ProductList> productList { get; set; }
    }
}