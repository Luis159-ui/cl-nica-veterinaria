using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Servicios;

public class IndexModel(IUnitOfWork uow) : PageModel
{
 public List<Servicio> Servicios { get; set; } = [];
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
 var query = uow.ServiciosQueryable;
 if (!string.IsNullOrWhiteSpace(q))
 {
 query = query.Where(s => EF.Functions.Like(s.Nombre, $"%{q}%"));
 }

 TotalCount = await query.CountAsync();
 TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
 if (PageNumber <1) PageNumber =1;
 if (TotalPages >0 && PageNumber > TotalPages) PageNumber = TotalPages;

 Servicios = await query
 .OrderBy(s => s.Nombre)
 .Skip((PageNumber -1) * PageSize)
 .Take(PageSize)
 .ToListAsync();
 }

 public async Task<IActionResult> OnPostBulkDeleteAsync()
 {
 if (SelectedIds.Count ==0)
 {
 TempData["ServicioWarning"] = "No seleccionaste servicios.";
 return RedirectToPage(new { q = Q, PageNumber });
 }
 var deleted = await uow.DeleteServiciosAsync(SelectedIds);
 TempData["ServicioWarning"] = $"Se eliminaron {deleted} servicios.";
 return RedirectToPage(new { q = Q, PageNumber });
 }
}
