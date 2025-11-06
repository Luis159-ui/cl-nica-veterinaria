using System.ComponentModel.DataAnnotations;

namespace PetCareService.Domain.Entities;

public class Cliente
{
 public int Id { get; set; }

 [Required, StringLength(100)]
 public string Nombre { get; set; } = default!;

 [Required, StringLength(150)]
 public string Apellido { get; set; } = default!;

 [StringLength(200)]
 public string? Direccion { get; set; }

 [StringLength(20)]
 public string? Telefono { get; set; }

 [EmailAddress, StringLength(150)]
 public string? Email { get; set; }

 public ICollection<Mascota> Mascotas { get; set; } = new List<Mascota>();
}