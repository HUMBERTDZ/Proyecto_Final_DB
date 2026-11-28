namespace Veterinaria_DB.Models;

public class Servicio
{
    public int ServicioId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal PrecioBase { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<CitaServicio> Citas { get; set; } = new List<CitaServicio>();
}