namespace TITan.Models.Jolidey
{
    public class DestinationList
    {
        public string destinationCode { get; set; }
        public string destinationName { get; set; }
        public string destinationType { get; set; }
        public bool searchAllowed { get; set; }
        public List<ChildDestination> childDestinations { get; set; }
        public List<object> zoneProducts { get; set; }
    }
}