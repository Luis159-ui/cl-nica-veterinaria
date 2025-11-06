using System.ComponentModel.DataAnnotations;

namespace PetCareService.Domain.Entities;

public class Veterinario
{
 public int Id { get; set; }

 [Required, StringLength(120)]
 public string Nombre { get; set; } = default!;

 [Required, StringLength(150)]
 public string Apellido { get; set; } = default!;

 [StringLength(50)]
 public string? Matricula { get; set; }

 [StringLength(20)]
 public string? Telefono { get; set; }

 [EmailAddress, StringLength(150)]
 public string? Email { get; set; }

 public ICollection<Consulta> Consultas { get; set; } = new List<Consulta>();
}