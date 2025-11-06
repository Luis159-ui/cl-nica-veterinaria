using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Repositories;
using PetCareService.Web.DTOs;
using X.PagedList;

namespace PetCareService.Web.Controllers;

[Authorize]
public class ServiciosController : Controller
{
 private readonly IUnitOfWork _uow;
 private readonly IMapper _mapper;

 public ServiciosController(IUnitOfWork uow, IMapper mapper)
 {
 _uow = uow;
 _mapper = mapper;
 }

 public async Task<IActionResult> Index(string? q, int? page)
 {
 var pageNumber = page ??1;
 const int pageSize =10;
 var query = _uow.ServiciosQueryable;
 if (!string.IsNullOrWhiteSpace(q))
 query = query.Where(s => EF.Functions.Like(s.Nombre, $"%{q}%"));
 var dtos = await query
 .ProjectTo<ServicioDto>(_mapper.ConfigurationProvider)
 .ToPagedListAsync(pageNumber, pageSize);
 ViewBag.Query = q;
 return View(dtos);
 }

 public IActionResult Create()
 {
 return View(new ServicioDto());
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create(ServicioDto dto)
 {
 if (!ModelState.IsValid) return View(dto);
 var entity = _mapper.Map<PetCareService.Domain.Entities.Servicio>(dto);
 await _uow.Servicios.AddAsync(entity);
 await _uow.CommitAsync();
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Edit(int id)
 {
 var s = await _uow.Servicios.GetByIdAsync(id);
 if (s == null) return NotFound();
 var dto = _mapper.Map<ServicioDto>(s);
 return View(dto);
 }

 [HttpPost]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> Edit(int id, ServicioDto dto)
 {
 if (id != dto.Id) return BadRequest();
 if (!ModelState.IsValid) return View(dto);
 var s = await _uow.Servicios.GetByIdAsync(id);
 if (s == null) return NotFound();
 _mapper.Map(dto, s);
 _uow.Servicios.Update(s);
 await _uow.CommitAsync();
 return RedirectToAction(nameof(Index));
 }

 public async Task<IActionResult> Delete(int id)
 {
 var s = await _uow.Servicios.GetByIdAsync(id);
 if (s == null) return NotFound();
 var dto = _mapper.Map<ServicioDto>(s);
 return View(dto);
 }

 [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
 public async Task<IActionResult> DeleteConfirmed(int id)
 {
 var s = await _uow.Servicios.GetByIdAsync(id);
 if (s == null) return NotFound();
 _uow.Servicios.Remove(s);
 await _uow.CommitAsync();
 return RedirectToAction(nameof(Index));
 }
}
