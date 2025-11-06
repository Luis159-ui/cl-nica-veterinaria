using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Consultas;

public class CreateModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Consulta Input { get; set; } = new();
 [BindProperty] public List<DetalleItem> Detalles { get; set; } = new() { new DetalleItem() };
 public List<SelectListItem> MascotasOptions { get; set; } = new();
 public List<SelectListItem> VeterinariosOptions { get; set; } = new();
 public List<SelectListItem> ServiciosOptions { get; set; } = new();
 public Dictionary<int, decimal> ServiciosPrecios { get; set; } = new();
 public bool CanCreate { get; set; }

 // Campo auxiliar para binding de fecha/hora
 [BindProperty]
 public DateTime FechaInput { get; set; } = DateTime.Now;

 public class DetalleItem { public int ServicioId { get; set; } }

 public async Task OnGetAsync()
 {
 FechaInput = DateTime.Now;
 await LoadOptions();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 await LoadOptions();
 if (!CanCreate)
 {
 ModelState.AddModelError(string.Empty, "Debes crear al menos una Mascota, un Veterinario y un Servicio para registrar una consulta.");
 return Page();
 }

 // Evitar validación de navegaciones no enlazadas
 ModelState.Remove("Input.Mascota");
 ModelState.Remove("Input.Veterinario");

 // Ignorar campos que se calculan o que no vienen del formulario
 ModelState.Remove("Input.Total");
 ModelState.Remove("Input.Fecha");

 // Veterinario obligatorio en creación
 if (!Input.VeterinarioId.HasValue || Input.VeterinarioId.Value <=0)
 {
 ModelState.AddModelError("Input.VeterinarioId", "El campo Veterinario es obligatorio.");
 return Page();
 }

 // Unicidad básica: misma mascota y fecha (día) no repetir
 var fechaDia = FechaInput.Date;
 var existeConsultaHoy = await uow.ConsultasQueryable.AnyAsync(c => c.MascotaId == Input.MascotaId && c.Fecha.Date == fechaDia);
 if (existeConsultaHoy)
 {
 ModelState.AddModelError(string.Empty, "Ya existe una consulta para esta mascota en la fecha seleccionada.");
 return Page();
 }

 // Mapear fecha local desde el campo auxiliar
 Input.Fecha = DateTime.SpecifyKind(FechaInput, DateTimeKind.Local).ToUniversalTime();

 var lineasValidas = (Detalles ?? []).Where(d => d.ServicioId >0).ToList();
 if (!lineasValidas.Any())
 {
 ModelState.AddModelError(string.Empty, "Debes agregar al menos un servicio.");
 return Page();
 }
 if (!ModelState.IsValid)
 {
 return Page();
 }

 await uow.Consultas.AddAsync(Input);
 await uow.CommitAsync();

 var idsServicios = lineasValidas.Select(l => l.ServicioId).Distinct().ToList();
 var serviciosDic = await uow.ServiciosQueryable.Where(s => idsServicios.Contains(s.Id)).ToDictionaryAsync(s => s.Id, s => s);
 var detalles = new List<DetalleConsulta>();
 foreach (var l in lineasValidas)
 {
 if (!serviciosDic.TryGetValue(l.ServicioId, out var srv)) continue;
 var precio = srv.CostoBase;
 detalles.Add(new DetalleConsulta
 {
 ConsultaId = Input.Id,
 ServicioId = srv.Id,
 Cantidad =1,
 PrecioUnitario = precio,
 Subtotal = precio
 });
 }
 if (detalles.Count ==0)
 {
 ModelState.AddModelError(string.Empty, "Los servicios seleccionados no son válidos.");
 return Page();
 }
 await uow.Detalles.AddRangeAsync(detalles);
 Input.Total = detalles.Sum(d => d.Subtotal);
 await uow.CommitAsync();
 TempData["ConsultaSuccess"] = "Consulta guardada correctamente.";
 return RedirectToPage("Details", new { id = Input.Id });
 }

 private async Task LoadOptions()
 {
 MascotasOptions = await uow.MascotasQueryable.Include(m => m.Cliente)
 .OrderBy(m => m.Nombre)
 .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nombre + " (" + m.Cliente.Nombre + " " + m.Cliente.Apellido + ")" })
 .ToListAsync();
 VeterinariosOptions = await uow.VeterinariosQueryable
 .OrderBy(v => v.Apellido).ThenBy(v => v.Nombre)
 .Select(v => new SelectListItem { Value = v.Id.ToString(), Text = v.Nombre + " " + v.Apellido })
 .ToListAsync();
 var servicios = await uow.ServiciosQueryable
 .OrderBy(s => s.Nombre)
 .Select(s => new { s.Id, s.Nombre, s.CostoBase })
 .ToListAsync();
 ServiciosOptions = servicios.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Nombre }).ToList();
 ServiciosPrecios = servicios.ToDictionary(s => s.Id, s => s.CostoBase);
 CanCreate = MascotasOptions.Count >0 && ServiciosOptions.Count >0 && VeterinariosOptions.Count >0;
 }
}
