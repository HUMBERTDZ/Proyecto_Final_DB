namespace Veterinaria_DB.Models;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Veterinario
{
    public int Id { get; set; }

    [Display(Name = "Nombre completo")]
    [Column(TypeName = "nvarchar(100)")]
    [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
    [Required(ErrorMessage = "El nombre del veterinario es obligatorio.")]
    public string Nombre { get; set; } = null!;

    [Display(Name = "Cédula profesional")]
    [Column(TypeName = "varchar(30)")]
    [MaxLength(30, ErrorMessage = "La cédula no puede tener más de 30 caracteres.")]
    [Required(ErrorMessage = "La cédula profesional es obligatoria.")]
    public string CedulaProfesional { get; set; } = null!;

    [Display(Name = "Teléfono")]
    [Column(TypeName = "varchar(20)")]
    [MaxLength(20, ErrorMessage = "El teléfono no puede tener más de 20 caracteres.")]
    [Phone(ErrorMessage = "Ingresa un teléfono válido.")]
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    public string Telefono { get; set; } = null!;

    [Display(Name = "Correo electrónico")]
    [Column(TypeName = "nvarchar(120)")]
    [MaxLength(120, ErrorMessage = "El correo no puede tener más de 120 caracteres.")]
    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    public string Correo { get; set; } = null!;

    [Display(Name = "Activo")]
    [Column(TypeName = "bit")]
    public bool Activo { get; set; } = true;

    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}