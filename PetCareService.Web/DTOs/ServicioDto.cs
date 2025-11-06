using System.ComponentModel.DataAnnotations;

namespace PetCareService.Web.DTOs;

public class ServicioDto
{
 public int Id { get; set; }
 [Required(ErrorMessage = "El nombre es obligatorio"), StringLength(150)]
 [Display(Name = "Nombre")]
 public string Nombre { get; set; } = string.Empty;
 [StringLength(300)]
 [Display(Name = "Descripción")]
 public string? Descripcion { get; set; }
 [Range(0,999999.99, ErrorMessage = "El costo debe ser un valor válido")]
 [Display(Name = "Costo base")]
 public decimal CostoBase { get; set; }
}
