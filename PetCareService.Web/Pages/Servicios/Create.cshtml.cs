using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Servicios;

public class CreateModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Servicio Input { get; set; } = new();
 public void OnGet() {}
 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid) return Page();
 await uow.Servicios.AddAsync(Input);
 await uow.CommitAsync();
 TempData["ServicioSuccess"] = "Servicio creado correctamente.";
 return RedirectToPage("Index");
 }
}
