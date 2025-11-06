using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Veterinarios;

public class EditModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Veterinario Input { get; set; } = new();
 public async Task<IActionResult> OnGetAsync(int id)
 {
 var entity = await uow.Veterinarios.GetByIdAsync(id);
 if (entity == null) return NotFound();
 Input = entity;
 return Page();
 }
 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid) return Page();
 var db = await uow.Veterinarios.GetByIdAsync(Input.Id);
 if (db == null) return NotFound();
 db.Nombre = Input.Nombre;
 db.Apellido = Input.Apellido;
 db.Matricula = Input.Matricula;
 db.Email = Input.Email;
 db.Telefono = Input.Telefono;
 await uow.CommitAsync();
 return RedirectToPage("Index");
 }
}
