using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Infrastructure.Seeding;

namespace PetCareService.Web.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ResetModel : PageModel
{
 private readonly DataSeeder _seeder;
 public ResetModel(DataSeeder seeder) => _seeder = seeder;

 public void OnGet() {}

 public async Task<IActionResult> OnPost()
 {
 // Eliminar todos los datos de negocio (no identidad) y NO reinsertar nada
 await _seeder.ClearDomainDataAsync();
 TempData["ResetMessage"] = "Todos los datos de negocio fueron eliminados.";
 return RedirectToPage();
 }

 public async Task<IActionResult> OnPostSeed10Async()
 {
 await _seeder.SeedSampleAsync(10);
 TempData["ResetMessage"] = "Se agregaron 10 registros en cada entidad (sin duplicados).";
 return RedirectToPage();
 }

 public async Task<IActionResult> OnPostSeed16Async()
 {
 await _seeder.SeedSampleRealisticAsync(16);
 TempData["ResetMessage"] = "Se agregaron 16 registros realistas por entidad (sin duplicados).";
 return RedirectToPage();
 }

 // Eliminar el último lote insertado por el seeder (tag en memoria)
 public async Task<IActionResult> OnPostRemoveLastSeedAsync()
 {
 await _seeder.RemoveLastSeedAsync();
 TempData["ResetMessage"] = "Se eliminó el último lote insertado por el seeder.";
 return RedirectToPage();
 }
}
