namespace Veterinaria_DB.Models;

public class Cita
{
    public int CitaId { get; set; }
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = null!;
    public string Estado { get; set; } = "Programada";
    public string? Notas { get; set; }
    public Mascota Mascota { get; set; } = null!;
    public Veterinario Veterinario { get; set; } = null!;
    public ICollection<CitaServicio> Servicios { get; set; } = new List<CitaServicio>();
}