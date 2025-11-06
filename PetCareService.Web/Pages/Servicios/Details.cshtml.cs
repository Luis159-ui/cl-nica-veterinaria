using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Servicios;

public class DetailsModel(IUnitOfWork uow) : PageModel
{
 public Servicio? Entity { get; set; }
 public async Task OnGetAsync(int id)
 {
 Entity = await uow.Servicios.GetByIdAsync(id);
 }
}
