namespace TITan.Models.newblue
{
    public class Price
    {
        public string type { get; set; }
        public decimal? amount { get; set; }
        //public Detail details { get; set; }
        public List<Rule> rules { get; set; }
        public string token { get; set; }
    }
}