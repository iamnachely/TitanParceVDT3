namespace TITan.Models.newblue
{

    public class Component
    {
        public string code { get; set; }
        public string type { get; set; }
        public int minSelectedItems { get; set; }
        public int maxSelectedItems { get; set; }
        public string start { get; set; }
        public string end { get; set; }
        public List<Option> options { get; set; }
        public string subtype { get; set; }
        public string name { get; set; }
    }
}