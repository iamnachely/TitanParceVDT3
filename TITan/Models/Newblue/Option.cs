namespace TITan.Models.newblue
{
    public class Option
    {
        public string type { get; set; }
        public string status { get; set; }
        public List<Segment> segments { get; set; }
        public List<Baggage> baggage { get; set; }
        public List<Price> prices { get; set; }
        public TimeLimit timeLimit { get; set; }
        public string code { get; set; }
        public string name { get; set; }
        public List<object> operativeDates { get; set; }
        public string details { get; set; }
        public List<Room> rooms { get; set; }
        public List<Meal> meals { get; set; }
        public bool? refundable { get; set; }
    }
}
