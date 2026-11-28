namespace Veterinaria_DB.Models;

public class Veterinario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string CedulaProfesional { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public bool Activo { get; set; } = true;
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}