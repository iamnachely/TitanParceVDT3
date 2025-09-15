namespace TITan.Models.Jolidey
{
    public class RoomList
    {
        public string groupId { get; set; }
        public string roomTypeCode { get; set; }
        public string roomTypeName { get; set; }
        public int quantity { get; set; }
        public RoomAmount roomAmount { get; set; }
    }
}