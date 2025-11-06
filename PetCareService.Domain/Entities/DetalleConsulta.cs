using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetCareService.Domain.Entities;

public class DetalleConsulta
{
 public int Id { get; set; }

 [Required]
 public int ConsultaId { get; set; }
 public Consulta Consulta { get; set; } = default!;

 [Required]
 public int ServicioId { get; set; }
 public Servicio Servicio { get; set; } = default!;

 [Range(1,9999)]
 public int Cantidad { get; set; } =1;

 [Range(0,999999.99)]
 [Column(TypeName = "decimal(18,2)")]
 public decimal PrecioUnitario { get; set; }

 [Range(0,999999.99)]
 [Column(TypeName = "decimal(18,2)")]
 public decimal Subtotal { get; set; }
}