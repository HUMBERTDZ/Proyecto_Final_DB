namespace Veterinaria_DB.Models;

public class CitaServicio
{
    public int CitaId { get; set; }
    public int ServicioId { get; set; }
    public short Cantidad { get; set; } = 1;
    public decimal PrecioAplicado { get; set; }
    public Cita Cita { get; set; } = null!;
    public Servicio Servicio { get; set; } = null!;
}