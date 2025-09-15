using Common.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TITan.Models;

public class CircuitoViewModel
{
    public string? Nombre_Circuito { get; set; }       // PK (con id_idioma)
    public string? Id_Idioma { get; set; }             // Select
    public string? Id_Proveedor { get; set; }          // Tour Operador
    public short? Noches { get; set; }                 // Número de noches
    public string? Caratula { get; set; }              // Nombre imagen
    public string? Itinerario { get; set; }            // Descripción larga

    // Para los selects:
    public SelectList? Idiomas { get; set; }
    public SelectList? Proveedores { get; set; }
}

