namespace TITan.Models.Jolidey
{
    public class RequesDestination
    {
        public string locale { get; set; } = "es_ES";
        public string echo { get; set; } = "DummyEchoToken";

        public Authentication authentication { get; set; }

        public string brandCode { get; set; }
        public string categoryCode { get; set; }
    }
}