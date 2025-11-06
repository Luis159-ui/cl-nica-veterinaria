using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Veterinarios;

public class CreateModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Veterinario Input { get; set; } = new();
 public void OnGet() {}
 public async Task<IActionResult> OnPostAsync()
 {
 if (!ModelState.IsValid) return Page();
 await uow.Veterinarios.AddAsync(Input);
 await uow.CommitAsync();
 return RedirectToPage("Index");
 }
}
