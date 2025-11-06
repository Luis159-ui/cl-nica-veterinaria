using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Consultas;

public class DeleteModel(IUnitOfWork uow) : PageModel
{
 [BindProperty(SupportsGet = true)] public int Id { get; set; }
 public Consulta? Entity { get; set; }
 public int DetallesCount { get; set; }
 public async Task<IActionResult> OnGetAsync()
 {
 Entity = await uow.ConsultasQueryable.Include(c => c.Mascota).Include(c => c.Veterinario).FirstOrDefaultAsync(c => c.Id == Id);
 if (Entity == null) return NotFound();
 DetallesCount = await uow.Detalles.Query().CountAsync(d => d.ConsultaId == Id);
 return Page();
 }
 public async Task<IActionResult> OnPostAsync()
 {
 DetallesCount = await uow.Detalles.Query().CountAsync(d => d.ConsultaId == Id);
 var entity = await uow.Consultas.GetByIdAsync(Id);
 if (entity == null) return NotFound();
 uow.Consultas.Remove(entity);
 await uow.CommitAsync();
 TempData["Success"] = $"Consulta eliminada. Se eliminaron {DetallesCount} detalles por cascada.";
 return RedirectToPage("Index");
 }
}
