namespace TITan.Models.Jolidey
{
    public class SegmentList
    {
        // Dictionary<string, SegmentoIntegracion> segments { get; set; }
        public string company { get; set; }
        public string idSegment { get; set; }
        public string transportNumber { get; set; }
        public string operatedBy { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public DateTime departureDateTime { get; set; }
        public DateTime arrivalDateTime { get; set; }
        public int duration { get; set; }
        public string transportType { get; set; }
    }


    public class SegmentoIntegracion
    {
        //public string company { get; set; }
        //public string idSegment { get; set; }
        //public string transportNumber { get; set; }
        //public string operatedBy { get; set; }
        //public string origin { get; set; }
        //public string destination { get; set; }
        //public DateTime departureDateTime { get; set; }
        //public DateTime arrivalDateTime { get; set; }
        //public string transportClass { get; set; }
        //public string cabin { get; set; }
        //public string transportType { get; set; }


        public string company { get; set; }
        public string idSegment { get; set; }
        public string transportNumber { get; set; }
        public string operatedBy { get; set; }
        public string origin { get; set; }
        public string destination { get; set; }
        public DateTime departureDateTime { get; set; }
        public DateTime arrivalDateTime { get; set; }
        public int duration { get; set; }
        public string transportType { get; set; }
    }
}