using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Consultas;

public class IndexModel(IUnitOfWork uow) : PageModel
{
 public List<Consulta> Consultas { get; set; } = [];

 // Filtros
 [BindProperty(SupportsGet = true)] public string? Q { get; set; }
 [BindProperty(SupportsGet = true)] public DateTime? Desde { get; set; }
 [BindProperty(SupportsGet = true)] public DateTime? Hasta { get; set; }
 [BindProperty(SupportsGet = true)] public int? VeterinarioId { get; set; }
 [BindProperty(SupportsGet = true)] public int? MascotaId { get; set; }
 [BindProperty(SupportsGet = true)] public int? ServicioId { get; set; }

 // Paginación
 [BindProperty(SupportsGet = true)] public int PageNumber { get; set; } =1;
 public int TotalPages { get; set; }
 public int TotalCount { get; set; }
 private const int PageSize =10;

 // Selección masiva
 [BindProperty] public List<int> SelectedIds { get; set; } = new();

 // Opciones filtros
 public IEnumerable<SelectListItem> VeterinariosOptions { get; set; } = Enumerable.Empty<SelectListItem>();
 public IEnumerable<SelectListItem> MascotasOptions { get; set; } = Enumerable.Empty<SelectListItem>();
 public IEnumerable<SelectListItem> ServiciosOptions { get; set; } = Enumerable.Empty<SelectListItem>();

 public async Task OnGetAsync()
 {
 // Construir consulta base
 IQueryable<Consulta> query = uow.ConsultasQueryable
 .Include(c => c.Mascota)
 .Include(c => c.Veterinario)
 .Include(c => c.Detalles).ThenInclude(d => d.Servicio);

 // Aplicar filtros
 if (!string.IsNullOrWhiteSpace(Q))
 {
 query = query.Where(c => EF.Functions.Like(c.Mascota.Nombre, $"%{Q}%")
 || EF.Functions.Like((c.Veterinario.Nombre + " " + c.Veterinario.Apellido), $"%{Q}%")
 || EF.Functions.Like(c.Observaciones ?? "", $"%{Q}%"));
 }
 if (Desde.HasValue)
 {
 query = query.Where(c => c.Fecha >= Desde.Value);
 }
 if (Hasta.HasValue)
 {
 var to = Hasta.Value.Date.AddDays(1); // inclusivo
 query = query.Where(c => c.Fecha < to);
 }
 if (VeterinarioId.HasValue)
 {
 query = query.Where(c => c.VeterinarioId == VeterinarioId.Value);
 }
 if (MascotaId.HasValue)
 {
 query = query.Where(c => c.MascotaId == MascotaId.Value);
 }
 if (ServicioId.HasValue)
 {
 query = query.Where(c => c.Detalles.Any(d => d.ServicioId == ServicioId.Value));
 }

 // Conteo total y paginación
 TotalCount = await query.CountAsync();
 TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
 if (PageNumber <1) PageNumber =1;
 if (TotalPages >0 && PageNumber > TotalPages) PageNumber = TotalPages;

 Consultas = await query
 .OrderByDescending(c => c.Fecha)
 .Skip((PageNumber -1) * PageSize)
 .Take(PageSize)
 .AsNoTracking()
 .ToListAsync();

 await LoadOptions();
 }

 public async Task<IActionResult> OnPostBulkDeleteAsync()
 {
 if (SelectedIds.Count ==0)
 {
 TempData["Success"] = "No seleccionaste consultas.";
 return RedirectToPage(new { Q, Desde, Hasta, VeterinarioId, MascotaId, ServicioId, PageNumber });
 }
 var deleted = await uow.DeleteConsultasAsync(SelectedIds);
 TempData["Success"] = $"Se eliminaron {deleted} consultas.";
 return RedirectToPage(new { Q, Desde, Hasta, VeterinarioId, MascotaId, ServicioId, PageNumber });
 }

 private async Task LoadOptions()
 {
 VeterinariosOptions = await uow.VeterinariosQueryable
 .OrderBy(v => v.Apellido).ThenBy(v => v.Nombre)
 .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Nombre + " " + v.Apellido })
 .ToListAsync();
 MascotasOptions = await uow.MascotasQueryable
 .OrderBy(m => m.Nombre)
 .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre })
 .ToListAsync();
 ServiciosOptions = await uow.ServiciosQueryable
 .OrderBy(s => s.Nombre)
 .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Nombre })
 .ToListAsync();
 }
}
