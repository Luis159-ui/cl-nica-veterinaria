using Microsoft.AspNetCore.Mvc.RazorPages;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Veterinarios;

public class DetailsModel(IUnitOfWork uow) : PageModel
{
 public Veterinario? Entity { get; set; }
 public async Task OnGetAsync(int id)
 {
 Entity = await uow.Veterinarios.GetByIdAsync(id);
 }
}
