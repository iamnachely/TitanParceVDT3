namespace TITan.Models.Jolidey
{
    public class MealPlanList
    {
        public string mealPlanCode { get; set; }
        public string mealPlanName { get; set; }
        public List<HotelOptionList> hotelOptionList { get; set; }
    }
}