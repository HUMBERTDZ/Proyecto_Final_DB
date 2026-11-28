namespace Veterinaria_DB.Models;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CitaServicio
{
    public int Id { get; set; }
    public int ServicioId { get; set; }

    [Display(Name = "Cantidad")]
    [Column(TypeName = "smallint")]
    [Range(1, short.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public short Cantidad { get; set; } = 1;

    [Display(Name = "Precio aplicado")]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [Range(typeof(decimal), "0.00", "99999999.99",
        ErrorMessage = "El precio aplicado debe ser igual o mayor que cero.")]
    public decimal PrecioAplicado { get; set; }

    public Cita Cita { get; set; } = null!;
    public Servicio Servicio { get; set; } = null!;
}