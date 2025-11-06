using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Clientes;

public class EditModel(IUnitOfWork uow) : PageModel
{
 [BindProperty]
 public Cliente Input { get; set; } = new();

 public async Task<IActionResult> OnGetAsync(int id)
 {
 var entity = await uow.Clientes.GetByIdAsync(id);
 if (entity == null) return NotFound();
 Input = entity;
 return Page();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid) return Page();
 var db = await uow.Clientes.GetByIdAsync(Input.Id);
 if (db == null) return NotFound();

 db.Nombre = Input.Nombre;
 db.Apellido = Input.Apellido;
 db.Email = Input.Email;
 db.Telefono = Input.Telefono;
 db.Direccion = Input.Direccion;
 await uow.CommitAsync();
 TempData["ClienteSuccess"] = "Cliente actualizado correctamente.";
 return RedirectToPage("Index");
 }
}
