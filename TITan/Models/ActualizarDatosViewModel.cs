using System.ComponentModel.DataAnnotations;

public class ActualizarDatosViewModel
{
    [Required] public string IdIdioma { get; set; }
    [Required] public string IdTipoServicio { get; set; }
    [Required] public short IdCampanya { get; set; }
    [Required] public string IdMoneda { get; set; }
    [Required] public string IdPaisOrigen { get; set; }
    [Required] public string IdOrigen { get; set; }
    [Required] public string IdPaisDestino { get; set; }
    [Required] public string IdDestino { get; set; }
}

