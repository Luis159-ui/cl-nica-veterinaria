using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Pages.Consultas;

public class EditModel(IUnitOfWork uow) : PageModel
{
 [BindProperty] public Consulta Input { get; set; } = new();
 [BindProperty] public List<DetalleItem> Detalles { get; set; } = new();
 public IEnumerable<SelectListItem> MascotasOptions { get; set; } = Enumerable.Empty<SelectListItem>();
 public IEnumerable<SelectListItem> VeterinariosOptions { get; set; } = Enumerable.Empty<SelectListItem>();
 public IEnumerable<SelectListItem> ServiciosOptions { get; set; } = Enumerable.Empty<SelectListItem>();
 public Dictionary<int, decimal> ServiciosPrecios { get; set; } = new();

 public class DetalleItem
 {
 public int ServicioId { get; set; }
 public int Cantidad { get; set; } =1;
 }

 public async Task<IActionResult> OnGetAsync(int id)
 {
 var entity = await uow.Consultas.GetByIdAsync(id);
 if (entity == null) return NotFound();
 // Convertir UTC a local para edición
 Input = entity;
 if (Input.Fecha.Kind != DateTimeKind.Utc)
 {
 Input.Fecha = DateTime.SpecifyKind(Input.Fecha, DateTimeKind.Utc);
 }
 Input.Fecha = Input.Fecha.ToLocalTime();

 var existentes = await uow.Detalles.FindAsync(d => d.ConsultaId == id);
 Detalles = existentes
 .Select(d => new DetalleItem { ServicioId = d.ServicioId, Cantidad = d.Cantidad })
 .ToList();
 if (Detalles.Count ==0) Detalles.Add(new DetalleItem());

 await LoadOptions();
 return Page();
 }

 public async Task<IActionResult> OnPostAsync()
 {
 // Cargar listas para re-render en caso de error
 await LoadOptions();

 // Validación de líneas
 var lineasValidas = (Detalles ?? [])
 .Where(d => d.ServicioId >0 && d.Cantidad >0)
 .ToList();
 if (!lineasValidas.Any())
 {
 ModelState.AddModelError(string.Empty, "Debes agregar al menos un servicio.");
 return Page();
 }

 // Evitar validación de navegaciones y totales no ligados
 ModelState.Remove("Input.Mascota");
 ModelState.Remove("Input.Veterinario");
 ModelState.Remove("Input.Total");

 if (!ModelState.IsValid)
 {
 return Page();
 }

 var db = await uow.Consultas.GetByIdAsync(Input.Id);
 if (db == null) return NotFound();

 // Actualizar cabecera
 db.MascotaId = Input.MascotaId;
 db.VeterinarioId = Input.VeterinarioId; // puede ser null
 // Normalizar fecha a UTC (viene en hora local)
 if (Input.Fecha.Kind == DateTimeKind.Unspecified)
 db.Fecha = DateTime.SpecifyKind(Input.Fecha, DateTimeKind.Local).ToUniversalTime();
 else
 db.Fecha = Input.Fecha.ToUniversalTime();
 db.Observaciones = Input.Observaciones; // mantener observaciones

 // Reemplazar detalles
 var actuales = await uow.Detalles.FindAsync(d => d.ConsultaId == Input.Id);
 foreach (var d in actuales) uow.Detalles.Remove(d);

 var idsServicios = lineasValidas.Select(l => l.ServicioId).Distinct().ToList();
 var serviciosDic = await uow.ServiciosQueryable
 .Where(s => idsServicios.Contains(s.Id))
 .ToDictionaryAsync(s => s.Id, s => s);

 var nuevos = new List<DetalleConsulta>();
 foreach (var l in lineasValidas)
 {
 if (!serviciosDic.TryGetValue(l.ServicioId, out var srv)) continue;
 var precio = srv.CostoBase;
 var cantidad = l.Cantidad <=0 ?1 : l.Cantidad;
 nuevos.Add(new DetalleConsulta
 {
 ConsultaId = Input.Id,
 ServicioId = srv.Id,
 Cantidad = cantidad,
 PrecioUnitario = precio,
 Subtotal = precio * cantidad
 });
 }
 if (nuevos.Count ==0)
 {
 ModelState.AddModelError(string.Empty, "Los servicios seleccionados no son válidos.");
 return Page();
 }
 await uow.Detalles.AddRangeAsync(nuevos);
 db.Total = nuevos.Sum(n => n.Subtotal);
 await uow.CommitAsync();

 TempData["ConsultaUpdated"] = "Consulta actualizada correctamente.";
 return RedirectToPage("Details", new { id = db.Id });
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
 ServiciosOptions = servicios.Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Nombre });
 ServiciosPrecios = servicios.ToDictionary(s => s.Id, s => s.CostoBase);
 }
}
