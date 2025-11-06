using System.ComponentModel.DataAnnotations;

namespace PetCareService.Domain.Entities;

public class Consulta
{
 public int Id { get; set; }

 [Required]
 public DateTime Fecha { get; set; } = DateTime.UtcNow;

 [StringLength(500)]
 public string? Observaciones { get; set; }

 [Required]
 public int MascotaId { get; set; }
 public Mascota Mascota { get; set; } = default!;

 // Hacer opcional para permitir eliminar Veterinario sin perder la Consulta
 public int? VeterinarioId { get; set; }
 public Veterinario? Veterinario { get; set; }

 [Range(0,999999.99)]
 public decimal Total { get; set; }

 public ICollection<DetalleConsulta> Detalles { get; set; } = new List<DetalleConsulta>();
}