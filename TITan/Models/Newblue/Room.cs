using TITan.Models.newblue;

namespace TITan.Models.newblue
{
    public class Room
    {
        public string code { get; set; }
        public string name { get; set; }
        public string distribution { get; set; }
        public List<Meal> mealPlanList { get; set; }
    }
}