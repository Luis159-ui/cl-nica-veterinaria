using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Mascotas;

public class DetailsModel(IUnitOfWork uow) : PageModel
{
 public Mascota? Entity { get; set; }
 public List<Consulta> Consultas { get; set; } = [];

 public async Task OnGetAsync(int id)
 {
 Entity = await uow.MascotasQueryable.Include(m => m.Cliente).FirstOrDefaultAsync(m => m.Id == id);
 if (Entity != null)
 {
 Consultas = await uow.ConsultasQueryable.Include(c => c.Veterinario).Where(c => c.MascotaId == Entity.Id).OrderByDescending(c => c.Fecha).ToListAsync();
 }
 }
}
