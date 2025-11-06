using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace PetCareService.Web.Pages.Clientes;

public class DetailsModel(IUnitOfWork uow) : PageModel
{
 public Cliente? Entity { get; set; }
 public List<Mascota> Mascotas { get; set; } = [];

 public async Task OnGetAsync(int id)
 {
 Entity = await uow.Clientes.GetByIdAsync(id);
 if (Entity != null)
 {
 Mascotas = await uow.MascotasQueryable.Where(m => m.ClienteId == Entity.Id).ToListAsync();
 }
 }
}
