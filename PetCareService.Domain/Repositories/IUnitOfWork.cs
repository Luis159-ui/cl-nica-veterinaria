using PetCareService.Domain.Entities;

namespace PetCareService.Domain.Repositories;

public interface IUnitOfWork : IAsyncDisposable
{
 IGenericRepository<Cliente> Clientes { get; }
 IGenericRepository<Mascota> Mascotas { get; }
 IGenericRepository<Veterinario> Veterinarios { get; }
 IGenericRepository<Servicio> Servicios { get; }
 IGenericRepository<Consulta> Consultas { get; }
 IGenericRepository<DetalleConsulta> Detalles { get; }

 // Expose queryables for better paging performance in controllers if needed
 IQueryable<Servicio> ServiciosQueryable { get; }
 IQueryable<Mascota> MascotasQueryable { get; }
 IQueryable<Veterinario> VeterinariosQueryable { get; }
 IQueryable<Cliente> ClientesQueryable { get; }
 IQueryable<Consulta> ConsultasQueryable { get; }

 Task<int> CommitAsync(CancellationToken cancellationToken = default);

 // Bulk deletes
 Task<int> DeleteClientesAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
 Task<int> DeleteMascotasAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
 Task<int> DeleteVeterinariosAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
 Task<int> DeleteServiciosAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
 Task<int> DeleteConsultasAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}
