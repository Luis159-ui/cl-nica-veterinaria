using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Clientes;

public class IndexModel(IUnitOfWork uow) : PageModel
{
 public List<Cliente> Clientes { get; set; } = [];
 [BindProperty(SupportsGet = true)] public string? Q { get; set; }

 // Paginación
 [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } =1;
 public int TotalPages { get; set; }
 public int TotalCount { get; set; }
 private const int PageSize =10;

 // Selección masiva
 [BindProperty] public List<int> SelectedIds { get; set; } = new();

 public async Task OnGetAsync()
 {
 var query = uow.ClientesQueryable;
 if (!string.IsNullOrWhiteSpace(Q))
 {
 query = query.Where(c => EF.Functions.Like(c.Nombre+" "+c.Apellido, $"%{Q}%") || (c.Email ?? "").Contains(Q));
 }

 TotalCount = await query.CountAsync();
 TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
 if (PageNumber <1) PageNumber =1;
 if (TotalPages >0 && PageNumber > TotalPages) PageNumber = TotalPages;

 Clientes = await query
 .OrderBy(c => c.Apellido).ThenBy(c => c.Nombre)
 .Skip((PageNumber -1) * PageSize)
 .Take(PageSize)
 .ToListAsync();
 }

 public async Task<IActionResult> OnPostBulkDeleteAsync()
 {
 if (SelectedIds.Count ==0)
 {
 TempData["ClienteWarning"] = "No seleccionaste clientes.";
 return RedirectToPage(new { Q, PageNumber });
 }
 var deleted = await uow.DeleteClientesAsync(SelectedIds);
 TempData["ClienteWarning"] = $"Se eliminaron {deleted} clientes.";
 return RedirectToPage(new { Q, PageNumber });
 }
}
