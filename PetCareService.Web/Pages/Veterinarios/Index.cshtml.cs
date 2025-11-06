using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Veterinarios;

public class IndexModel(IUnitOfWork uow) : PageModel
{
    public List<Veterinario> Veterinarios { get; set; } = [];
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
        var query = uow.VeterinariosQueryable;
        if (!string.IsNullOrWhiteSpace(Q))
        {
            query = query.Where(v => EF.Functions.Like(v.Nombre+" "+v.Apellido, $"%{Q}%") || EF.Functions.Like(v.Matricula ?? "", $"%{Q}%"));
        }

        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);
        if (PageNumber <1) PageNumber =1;
        if (TotalPages >0 && PageNumber > TotalPages) PageNumber = TotalPages;

        Veterinarios = await query
            .OrderBy(v => v.Apellido).ThenBy(v => v.Nombre)
            .Skip((PageNumber -1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostBulkDeleteAsync()
    {
        if (SelectedIds.Count ==0)
        {
            TempData["VeterinarioWarning"] = "No seleccionaste veterinarios.";
            return RedirectToPage(new { Q, PageNumber });
        }
        var deleted = await uow.DeleteVeterinariosAsync(SelectedIds);
        TempData["VeterinarioWarning"] = $"Se eliminaron {deleted} veterinarios.";
        return RedirectToPage(new { Q, PageNumber });
    }
}
