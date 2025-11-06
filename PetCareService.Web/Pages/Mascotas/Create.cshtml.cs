using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Mascotas;

public class CreateModel(IUnitOfWork uow) : PageModel
{
 [BindProperty]
 public Mascota Input { get; set; } = new();

 // Workaround de binding para DateOnly en formularios HTML
 [BindProperty]
 public DateTime? FechaNacimientoInput { get; set; }

 public List<SelectListItem> ClientesOptions { get; set; } = new();
 public List<SelectListItem> EspeciesOptions { get; set; } = new();
 public bool CanCreate { get; set; }

 public async Task OnGetAsync()
 {
 LoadEspecies();
 await LoadOptions();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 LoadEspecies();
 await LoadOptions();
 if (!CanCreate)
 {
 ModelState.AddModelError(string.Empty, "Debes crear al menos un Cliente antes de registrar una Mascota.");
 return Page();
 }

 // Evitar validación de la navegación no enlazada
 ModelState.Remove("Input.Cliente");

 // Mapear fecha desde el campo auxiliar si viene valor
 if (FechaNacimientoInput.HasValue)
 {
 Input.FechaNacimiento = DateOnly.FromDateTime(FechaNacimientoInput.Value.Date);
 }
 else
 {
 Input.FechaNacimiento = null;
 }

 // Validación de duplicados: mismo cliente + nombre
 var exists = await uow.MascotasQueryable.AnyAsync(m => m.ClienteId == Input.ClienteId && m.Nombre == Input.Nombre);
 if (exists)
 {
 ModelState.AddModelError(string.Empty, "Ya existe una mascota con ese nombre para el cliente seleccionado.");
 return Page();
 }

 if (!ModelState.IsValid)
 {
 return Page();
 }

 await uow.Mascotas.AddAsync(Input);
 await uow.CommitAsync();
 TempData["MascotaSuccess"] = "Mascota creada correctamente.";
 return RedirectToPage("Index");
 }

 private async Task LoadOptions()
 {
 ClientesOptions = await uow.ClientesQueryable
 .OrderBy(c => c.Apellido).ThenBy(c => c.Nombre)
 .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nombre + " " + c.Apellido })
 .ToListAsync();
 CanCreate = ClientesOptions.Count >0;
 }

 private void LoadEspecies()
 {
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
