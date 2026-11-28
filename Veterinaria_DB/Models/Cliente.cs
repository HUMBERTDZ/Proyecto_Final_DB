namespace Veterinaria_DB.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string? Correo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}