using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Consultas;

public class DetailsModel(IUnitOfWork uow) : PageModel
{
 public Consulta? Entity { get; set; }
 public async Task OnGetAsync(int id)
 {
 Entity = await uow.ConsultasQueryable
 .Include(c => c.Mascota)
 .Include(c => c.Veterinario)
 .Include(c => c.Detalles).ThenInclude(d => d.Servicio)
 .FirstOrDefaultAsync(c => c.Id == id);
 }
}
