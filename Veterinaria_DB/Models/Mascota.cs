namespace Veterinaria_DB.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Mascota
{
    public int Id { get; set; }
    public int ClienteId { get; set; }

    [Display(Name = "Nombre de la mascota")]
    [Column(TypeName = "nvarchar(60)")]
    [MaxLength(60, ErrorMessage = "El nombre no puede tener más de 60 caracteres.")]
    [Required(ErrorMessage = "El nombre de la mascota es obligatorio.")]
    public string Nombre { get; set; } = null!;

    [Display(Name = "Especie")]
    [Column(TypeName = "nvarchar(40)")]
    [MaxLength(40, ErrorMessage = "La especie no puede tener más de 40 caracteres.")]
    [Required(ErrorMessage = "La especie es obligatoria.")]
    public string Especie { get; set; } = null!;

    [Display(Name = "Raza")]
    [Column(TypeName = "nvarchar(60)")]
    [MaxLength(60, ErrorMessage = "La raza no puede tener más de 60 caracteres.")]
    public string? Raza { get; set; }

    [Display(Name = "Fecha de nacimiento")]
    [Column(TypeName = "date")]
    [DataType(DataType.Date)]
    public DateTime? FechaNacimiento { get; set; }

    [Display(Name = "Sexo")]
    [Column(TypeName = "char(1)")]
    [StringLength(1, ErrorMessage = "El sexo debe registrarse con una letra.")]
    [RegularExpression("^(H|M|D)$", ErrorMessage = "Usa H, M o D: hembra, macho o desconocido.")]
    public string? Sexo { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}