using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Dashboard;

public class IndexModel(IUnitOfWork uow) : PageModel
{
 public int ClientesCount { get; set; }
 public int MascotasCount { get; set; }
 public int VeterinariosCount { get; set; }
 public int ServiciosCount { get; set; }
 public int ConsultasCount { get; set; }
 public List<Consulta> UltimasConsultas { get; set; } = new();
 public async Task OnGetAsync()
 {
 ClientesCount = await uow.ClientesQueryable.CountAsync();
 MascotasCount = await uow.MascotasQueryable.CountAsync();
 VeterinariosCount = await uow.VeterinariosQueryable.CountAsync();
 ServiciosCount = await uow.ServiciosQueryable.CountAsync();
 ConsultasCount = await uow.ConsultasQueryable.CountAsync();
 UltimasConsultas = await uow.ConsultasQueryable
 .Include(c => c.Mascota)
 .Include(c => c.Veterinario)
 .OrderByDescending(c => c.Fecha)
 .Take(5)
 .ToListAsync();
 }
}
