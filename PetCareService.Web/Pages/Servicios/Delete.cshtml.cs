using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Servicios;

public class DeleteModel(IUnitOfWork uow) : PageModel
{
 [BindProperty(SupportsGet = true)] public int Id { get; set; }
 public Servicio? Entity { get; set; }
 public int DetallesCount { get; set; }
 public async Task<IActionResult> OnGetAsync()
 {
 Entity = await uow.Servicios.GetByIdAsync(Id);
 if (Entity == null) return NotFound();
 DetallesCount = await uow.Detalles.Query().CountAsync(d => d.ServicioId == Id);
 return Page();
 }
 public async Task<IActionResult> OnPostAsync()
 {
 // contar antes de eliminar
 DetallesCount = await uow.Detalles.Query().CountAsync(d => d.ServicioId == Id);
 var entity = await uow.Servicios.GetByIdAsync(Id);
 if (entity == null) return NotFound();
 uow.Servicios.Remove(entity);
 await uow.CommitAsync();
 TempData["ServicioWarning"] = $"Servicio eliminado. Se eliminaron {DetallesCount} detalles asociados por cascada.";
 return RedirectToPage("Index");
 }
}
