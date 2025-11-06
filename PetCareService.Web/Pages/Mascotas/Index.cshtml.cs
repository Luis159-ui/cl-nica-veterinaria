using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Mascotas;

public class IndexModel(IUnitOfWork uow) : PageModel
{
 public List<Mascota> Mascotas { get; set; } = [];
 public string? Q { get; set; }

 // Paginación
 [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } =1;
 public int TotalPages { get; set; }
 public int TotalCount { get; set; }
 private const int PageSize =10;

 // Selección masiva
 [BindProperty] public List<int> SelectedIds { get; set; } = new();

 public async Task OnGetAsync(string? q)
 {
 Q = q;
 var query = uow.MascotasQueryable.Include(m => m.Cliente).AsQueryable();
 if (!string.IsNullOrWhiteSpace(q))
 {
 query = query.Where(m => EF.Functions.Like(m.Nombre, $"%{q}%") || EF.Functions.Like(m.Especie, $"%{q}%"));
 }

 TotalCount = await query.CountAsync();
 TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
 if (PageNumber <1) PageNumber =1;
 if (TotalPages >0 && PageNumber > TotalPages) PageNumber = TotalPages;

 Mascotas = await query
 .OrderBy(m => m.Nombre)
 .Skip((PageNumber -1) * PageSize)
 .Take(PageSize)
 .ToListAsync();
 }

 public async Task<IActionResult> OnPostBulkDeleteAsync()
 {
 if (SelectedIds.Count ==0)
 {
 TempData["MascotaWarning"] = "No seleccionaste mascotas.";
 return RedirectToPage(new { q = Q, PageNumber });
 }
 var deleted = await uow.DeleteMascotasAsync(SelectedIds);
 TempData["MascotaWarning"] = $"Se eliminaron {deleted} mascotas.";
 return RedirectToPage(new { q = Q, PageNumber });
 }
}
