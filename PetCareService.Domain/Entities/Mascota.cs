using System.ComponentModel.DataAnnotations;

namespace PetCareService.Domain.Entities;

public class Mascota
{
 public int Id { get; set; }

 [Required, StringLength(100)]
 public string Nombre { get; set; } = default!;

 [Required, StringLength(50)]
 public string Especie { get; set; } = default!; // Perro, Gato, etc.

 [StringLength(50)]
 public string? Raza { get; set; }

 [DataType(DataType.Date)]
 public DateOnly? FechaNacimiento { get; set; }

 [Required]
 public int ClienteId { get; set; }
 public Cliente Cliente { get; set; } = default!;

 public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}