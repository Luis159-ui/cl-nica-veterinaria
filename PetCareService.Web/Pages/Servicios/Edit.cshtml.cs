using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Servicios;

public class EditModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Servicio Input { get; set; } = new();
 public async Task<IActionResult> OnGetAsync(int id)
 {
 var entity = await uow.Servicios.GetByIdAsync(id);
 if (entity == null) return NotFound();
 Input = entity;
 return Page();
 }
 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid) return Page();
 var db = await uow.Servicios.GetByIdAsync(Input.Id);
 if (db == null) return NotFound();
 db.Nombre = Input.Nombre;
 db.Descripcion = Input.Descripcion;
 db.CostoBase = Input.CostoBase;
 await uow.CommitAsync();
 TempData["ServicioSuccess"] = "Servicio actualizado correctamente.";
 return RedirectToPage("Index");
 }
}
