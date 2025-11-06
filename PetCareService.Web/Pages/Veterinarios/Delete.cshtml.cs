using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Veterinarios;

public class DeleteModel(IUnitOfWork uow) : PageModel
{
 [BindProperty(SupportsGet = true)] public int Id { get; set; }
 public Veterinario? Entity { get; set; }
 public int ConsultasCount { get; set; }
 public int DetallesCount { get; set; }
 public async Task<IActionResult> OnGetAsync()
 {
 Entity = await uow.Veterinarios.GetByIdAsync(Id);
 if (Entity == null) return NotFound();
 ConsultasCount = await uow.Consultas.Query().CountAsync(c => c.VeterinarioId == Id);
 if (ConsultasCount >0)
 {
 var consultaIds = await uow.Consultas.Query().Where(c => c.VeterinarioId == Id).Select(c => c.Id).ToListAsync();
 DetallesCount = await uow.Detalles.Query().CountAsync(d => consultaIds.Contains(d.ConsultaId));
 }
 return Page();
 }
 public async Task<IActionResult> OnPostAsync()
 {
 ConsultasCount = await uow.Consultas.Query().CountAsync(c => c.VeterinarioId == Id);
 if (ConsultasCount >0)
 {
 var consultaIds = await uow.Consultas.Query().Where(c => c.VeterinarioId == Id).Select(c => c.Id).ToListAsync();
 DetallesCount = await uow.Detalles.Query().CountAsync(d => consultaIds.Contains(d.ConsultaId));
 }
 var entity = await uow.Veterinarios.GetByIdAsync(Id);
 if (entity == null) return NotFound();
 uow.Veterinarios.Remove(entity);
 await uow.CommitAsync();
 TempData["VeterinarioWarning"] = $"Veterinario eliminado. Se eliminaron {ConsultasCount} consultas y {DetallesCount} detalles por cascada.";
 return RedirectToPage("Index");
 }
}
