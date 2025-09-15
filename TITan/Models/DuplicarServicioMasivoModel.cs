namespace TITan.Models
{
    public class DuplicarServicioMasivoModel
    {
        public List<int> IdsServicios { get; set; } = new();
        public string IdIdioma { get; set; }
        public short? IdCampanya { get; set; }
        public string CodigoEstacionOrigen { get; set; }
        public string Origen { get; set; }
        public string Pais { get; set; }
    }

}
