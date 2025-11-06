using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PetCareService.Domain.Entities;
using PetCareService.Domain.Repositories;
using PetCareService.Infrastructure.Data;

namespace PetCareService.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
 private readonly PetCareDbContext _context;
 private IDbContextTransaction? _currentTransaction;

 public UnitOfWork(PetCareDbContext context)
 {
 _context = context;
 Clientes = new GenericRepository<Cliente>(_context);
 Mascotas = new GenericRepository<Mascota>(_context);
 Veterinarios = new GenericRepository<Veterinario>(_context);
 Servicios = new GenericRepository<Servicio>(_context);
 Consultas = new GenericRepository<Consulta>(_context);
 Detalles = new GenericRepository<DetalleConsulta>(_context);
 }

 public IGenericRepository<Cliente> Clientes { get; }
 public IGenericRepository<Mascota> Mascotas { get; }
 public IGenericRepository<Veterinario> Veterinarios { get; }
 public IGenericRepository<Servicio> Servicios { get; }
 public IGenericRepository<Consulta> Consultas { get; }
 public IGenericRepository<DetalleConsulta> Detalles { get; }

 public IQueryable<Servicio> ServiciosQueryable => _context.Servicios.AsNoTracking();
 public IQueryable<Mascota> MascotasQueryable => _context.Mascotas.AsNoTracking();
 public IQueryable<Veterinario> VeterinariosQueryable => _context.Veterinarios.AsNoTracking();
 public IQueryable<Cliente> ClientesQueryable => _context.Clientes.AsNoTracking();
 public IQueryable<Consulta> ConsultasQueryable => _context.Consultas.AsNoTracking();

 public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
 {
 try
 {
 if (_currentTransaction == null)
 _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);

 var result = await _context.SaveChangesAsync(cancellationToken);
 await _currentTransaction.CommitAsync(cancellationToken);
 return result;
 }
 catch
 {
 if (_currentTransaction != null)
 await _currentTransaction.RollbackAsync(cancellationToken);
 throw;
 }
 finally
 {
 if (_currentTransaction != null)
 {
 await _currentTransaction.DisposeAsync();
 _currentTransaction = null;
 }
 }
 }

 public async Task<int> DeleteClientesAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
 {
 var list = await _context.Clientes.Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);
 if (list.Count ==0) return 0;
 _context.Clientes.RemoveRange(list);
 return await _context.SaveChangesAsync(cancellationToken);
 }
 public async Task<int> DeleteMascotasAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
 {
 var list = await _context.Mascotas.Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);
 if (list.Count ==0) return 0;
 _context.Mascotas.RemoveRange(list);
 return await _context.SaveChangesAsync(cancellationToken);
 }
 public async Task<int> DeleteVeterinariosAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
 {
 var list = await _context.Veterinarios.Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);
 if (list.Count ==0) return 0;
 _context.Veterinarios.RemoveRange(list);
 return await _context.SaveChangesAsync(cancellationToken);
 }
 public async Task<int> DeleteServiciosAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
 {
 var list = await _context.Servicios.Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);
 if (list.Count ==0) return 0;
 _context.Servicios.RemoveRange(list);
 return await _context.SaveChangesAsync(cancellationToken);
 }
 public async Task<int> DeleteConsultasAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
 {
 var list = await _context.Consultas.Where(c => ids.Contains(c.Id)).ToListAsync(cancellationToken);
 if (list.Count ==0) return 0;
 _context.Consultas.RemoveRange(list);
 return await _context.SaveChangesAsync(cancellationToken);
 }

 public async ValueTask DisposeAsync()
 {
 if (_currentTransaction != null)
 {
 await _currentTransaction.DisposeAsync();
 _currentTransaction = null;
 }
 await _context.DisposeAsync();
 }
}
