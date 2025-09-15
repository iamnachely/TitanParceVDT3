namespace TITan.Models.newblue
{

    public class BaseRate
    {
        public string type { get; set; }
        public double amount { get; set; }
        public Currency currency { get; set; }
        public Detail details { get; set; }
        public List<object> rules { get; set; }
        public string token { get; set; }
    }
}