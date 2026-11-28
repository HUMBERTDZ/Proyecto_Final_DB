namespace Veterinaria_DB.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Cliente
{
    public int Id { get; set; }

    [Display(Name = "Nombre completo")]
    [Column(TypeName = "nvarchar(100)")]
    [MaxLength(100, ErrorMessage = "El nombre no puede tener más de 100 caracteres.")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    public string Nombre { get; set; } = null!;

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
    public string? Correo { get; set; }

    [Display(Name = "Fecha de registro")]
    [Column(TypeName = "datetime2")]
    public DateTime FechaRegistro { get; set; }

    public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}