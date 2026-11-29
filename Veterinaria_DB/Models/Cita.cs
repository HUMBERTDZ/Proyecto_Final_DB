namespace Veterinaria_DB.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Cita
{
    public int Id { get; set; }
    public int MascotaId { get; set; }
    public int VeterinarioId { get; set; }

    [Display(Name = "Fecha y hora")]
    [Column(TypeName = "datetime2")]
    [DataType(DataType.DateTime)]
    [Required(ErrorMessage = "La fecha y hora de la cita son obligatorias.")]
    public DateTime FechaHora { get; set; } = DateTime.Now;

    [Display(Name = "Motivo de la cita")]
    [Column(TypeName = "nvarchar(250)")]
    [MaxLength(250, ErrorMessage = "El motivo no puede tener más de 250 caracteres.")]
    [Required(ErrorMessage = "El motivo de la cita es obligatorio.")]
    public string Motivo { get; set; } = null!;

    [Display(Name = "Estado")]
    [Column(TypeName = "nvarchar(20)")]
    [MaxLength(20, ErrorMessage = "El estado no puede tener más de 20 caracteres.")]
    [RegularExpression("^(Programada|Atendida|Cancelada)$",
        ErrorMessage = "El estado debe ser Programada, Atendida o Cancelada.")]
    [Required(ErrorMessage = "El estado es obligatorio.")]
    public string Estado { get; set; } = "Programada";

    [Display(Name = "Notas")]
    [Column(TypeName = "nvarchar(1000)")]
    [MaxLength(1000, ErrorMessage = "Las notas no pueden tener más de 1000 caracteres.")]
    public string? Notas { get; set; }

    // Son navegaciones de EF Core, no campos que se envían desde el formulario.
    public Mascota? Mascota { get; set; }
    public Veterinario? Veterinario { get; set; }
    public ICollection<CitaServicio> Servicios { get; set; } = new List<CitaServicio>();
}
