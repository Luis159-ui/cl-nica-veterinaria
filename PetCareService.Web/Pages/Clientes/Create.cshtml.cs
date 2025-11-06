using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Clientes;

public class CreateModel(IUnitOfWork uow) : PageModel
{
 [BindProperty]
 public Cliente Input { get; set; } = new();

 public void OnGet() {}

 public async Task<IActionResult> OnPostAsync()
 {
 // Seguridad extra: evitar navegación no ligada
 ModelState.Remove("Input.Mascotas");
 if (!ModelState.IsValid) return Page();
 await uow.Clientes.AddAsync(Input);
 await uow.CommitAsync();
 TempData["ClienteSuccess"] = "Cliente guardado correctamente.";
 return RedirectToPage("Index");
 }
}
