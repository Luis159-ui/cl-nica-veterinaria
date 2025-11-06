using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Mascotas;

public class EditModel(IUnitOfWork uow) : PageModel
{
 [BindProperty]
 public Mascota Input { get; set; } = new();
 public List<SelectListItem> ClientesOptions { get; set; } = new();
 public List<SelectListItem> EspeciesOptions { get; set; } = new();

 public async Task<IActionResult> OnGetAsync(int id)
 {
 var entity = await uow.MascotasQueryable.Include(m => m.Cliente).FirstOrDefaultAsync(m => m.Id == id);
 if (entity == null) return NotFound();
 Input = entity;
 await LoadOptions();
 return Page();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 await LoadOptions();
 if (!ModelState.IsValid) return Page();
 var db = await uow.Mascotas.GetByIdAsync(Input.Id);
 if (db == null) return NotFound();
 db.Nombre = Input.Nombre;
 db.Especie = Input.Especie;
 db.Raza = Input.Raza;
 db.ClienteId = Input.ClienteId;
 db.FechaNacimiento = Input.FechaNacimiento;
 await uow.CommitAsync();
 TempData["MascotaSuccess"] = "Mascota actualizada correctamente.";
 return RedirectToPage("Index");
 }

 private async Task LoadOptions()
 {
 ClientesOptions = await uow.ClientesQueryable
 .OrderBy(c => c.Apellido).ThenBy(c => c.Nombre)
 .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre + " " + c.Apellido })
 .ToListAsync();
 EspeciesOptions = new()
 {
 new SelectListItem("Perro","Perro"),
 new SelectListItem("Gato","Gato"),
 new SelectListItem("Ave","Ave"),
 new SelectListItem("Conejo","Conejo"),
 new SelectListItem("Tortuga","Tortuga"),
 };
 }
}
