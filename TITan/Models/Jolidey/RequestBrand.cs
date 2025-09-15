namespace TITan.Models.Jolidey
{
    public class RequestBrand
    {
        public string locale { get; set; } = "es_ES";
        public string echo { get; set; } = "DummyEchoToken";

        public Authentication authentication { get; set; }
    }
}