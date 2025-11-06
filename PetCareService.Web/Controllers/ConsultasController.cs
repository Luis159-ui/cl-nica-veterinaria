using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;

namespace PetCareService.Web.Controllers;

[Authorize]
public class ConsultasController : Controller
{
 private readonly IUnitOfWork _uow;
 public ConsultasController(IUnitOfWork uow)
 {
 _uow = uow;
 }

 public async Task<IActionResult> Create()
 {
 ViewBag.Mascotas = await _uow.MascotasQueryable
 .Select(m => new { m.Id, Nombre = m.Nombre + " (" + m.Especie + ")" })
 .ToListAsync();
 ViewBag.Veterinarios = await _uow.VeterinariosQueryable
 .Select(v => new { v.Id, Nombre = v.Nombre + " " + v.Apellido })
 .ToListAsync();
 ViewBag.Servicios = await _uow.ServiciosQueryable
 .Select(s => new { s.Id, s.Nombre, s.CostoBase })
 .ToListAsync();
 return View();
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(int mascotaId, int veterinarioId, string items)
 {
 if (mascotaId <=0 || veterinarioId <=0) ModelState.AddModelError("", "Seleccione mascota y veterinario.");
 var list = System.Text.Json.JsonSerializer.Deserialize<List<CartItem>>(items ?? "[]") ?? new();
 if (list.Count ==0) ModelState.AddModelError("", "Agregue al menos un servicio.");
 if (!ModelState.IsValid) return await Create();

 var consulta = new Consulta
 {
 MascotaId = mascotaId,
 VeterinarioId = veterinarioId,
 Fecha = DateTime.UtcNow,
 Detalles = new List<DetalleConsulta>()
 };

 decimal total =0;
 foreach (var it in list)
 {
 var subtotal = it.PrecioUnitario * it.Cantidad;
 total += subtotal;
 consulta.Detalles.Add(new DetalleConsulta
 {
 ServicioId = it.ServicioId,
 Cantidad = it.Cantidad,
 PrecioUnitario = it.PrecioUnitario,
 Subtotal = subtotal
 });
 }
 consulta.Total = total;
 await _uow.Consultas.AddAsync(consulta);
 await _uow.CommitAsync();
 return RedirectToAction("Details", new { id = consulta.Id });
 }

 public async Task<IActionResult> Details(int id)
 {
 var c = await _uow.ConsultasQueryable
 .Include(x => x.Mascota)
 .Include(x => x.Veterinario)
 .Include(x => x.Detalles).ThenInclude(d => d.Servicio)
 .FirstOrDefaultAsync(x => x.Id == id);
 if (c == null) return NotFound();
 return View(c);
 }

 private record CartItem(int ServicioId, int Cantidad, decimal PrecioUnitario);
}
