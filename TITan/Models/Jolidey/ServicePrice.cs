namespace TITan.Models.Jolidey
{
    public class ServicePrice
    {
        public Total total { get; set; }
        public Commissionable commissionable { get; set; }
        public NonCommissionable nonCommissionable { get; set; }
        public Commission commission { get; set; }
        public CommissionTaxes commissionTaxes { get; set; }
        public bool bindingPrice { get; set; }
    }
}