namespace Veterinaria_DB.Models;


using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Servicio
{
    public int Id { get; set; }

    [Display(Name = "Nombre del servicio")]
    [Column(TypeName = "nvarchar(80)")]
    [MaxLength(80, ErrorMessage = "El nombre no puede tener más de 80 caracteres.")]
    [Required(ErrorMessage = "El nombre del servicio es obligatorio.")]
    public string Nombre { get; set; } = null!;

    [Display(Name = "Descripción")]
    [Column(TypeName = "nvarchar(250)")]
    [MaxLength(250, ErrorMessage = "La descripción no puede tener más de 250 caracteres.")]
    public string? Descripcion { get; set; }

    [Display(Name = "Precio base")]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [Range(typeof(decimal), "0.00", "99999999.99",
        ErrorMessage = "El precio debe ser igual o mayor que cero.")]
    public decimal PrecioBase { get; set; }

    [Display(Name = "Activo")]
    [Column(TypeName = "bit")]
    public bool Activo { get; set; } = true;

    public ICollection<CitaServicio> Citas { get; set; } = new List<CitaServicio>();
}