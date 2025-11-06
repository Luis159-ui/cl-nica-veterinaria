using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Clientes;

public class DeleteModel(IUnitOfWork uow) : PageModel
{
 [BindProperty(SupportsGet = true)] public int Id { get; set; }
 public Cliente? Entity { get; set; }
 public int MascotasCount { get; set; }
 public int ConsultasCount { get; set; }

 public async Task<IActionResult> OnGetAsync()
 {
 Entity = await uow.Clientes.Query().FirstOrDefaultAsync(c => c.Id == Id);
 if (Entity == null) return NotFound();
 MascotasCount = await uow.Mascotas.Query().CountAsync(m => m.ClienteId == Id);
 ConsultasCount = await uow.Consultas.Query()
 .Where(c => uow.Mascotas.Query().Where(m => m.ClienteId == Id).Select(m => m.Id).Contains(c.MascotaId))
 .CountAsync();
 return Page();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 var entity = await uow.Clientes.GetByIdAsync(Id);
 if (entity == null) return NotFound();
 uow.Clientes.Remove(entity);
 await uow.CommitAsync();
 TempData["ClienteWarning"] = $"Cliente eliminado. Se eliminaron {MascotasCount} mascotas y {ConsultasCount} consultas por cascada.";
 return RedirectToPage("Index");
 }
}
