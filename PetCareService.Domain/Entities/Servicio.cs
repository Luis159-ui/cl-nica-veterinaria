using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCareService.Domain.Entities;

public class Servicio
{
 public int Id { get; set; }

 [Required, StringLength(150)]
 public string Nombre { get; set; } = default!;

 [StringLength(300)]
 public string? Descripcion { get; set; }

 [Range(0,999999.99)]
 [Column(TypeName = "decimal(18,2)")]
 public decimal CostoBase { get; set; }

 public ICollection<DetalleConsulta> Detalles { get; set; } = new List<DetalleConsulta>();
}