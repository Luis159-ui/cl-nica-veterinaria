using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PetCareService.Domain.Entities;
using PetCareService.Infrastructure.Data;

namespace PetCareService.Infrastructure.Seeding;

public class DataSeeder
{
 private readonly PetCareDbContext _db;
 private readonly UserManager<IdentityUser> _userManager;
 private readonly RoleManager<IdentityRole> _roleManager;
 private readonly ILogger<DataSeeder> _logger;

 // Mantener el último tag de seeding en memoria durante el ciclo de vida de la app
 private static string? _lastSeedTag;

 public DataSeeder(PetCareDbContext db, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, ILogger<DataSeeder> logger)
 {
 _db = db;
 _userManager = userManager;
 _roleManager = roleManager;
 _logger = logger;
 }

 private static string NewSeedTag() => $"b{Guid.NewGuid().ToString("N")[..8]}"; // corto para caber en límites

 // Eliminar datos de entidades de dominio (no toca tablas de identidad)
 public async Task ClearDomainDataAsync()
 {
 await using var tx = await _db.Database.BeginTransactionAsync();
 try
 {
 // Borrar en orden de FK para evitar violaciones
 await _db.DetallesConsulta.ExecuteDeleteAsync();
 await _db.Consultas.ExecuteDeleteAsync();
 await _db.Mascotas.ExecuteDeleteAsync();
 await _db.Servicios.ExecuteDeleteAsync();
 await _db.Veterinarios.ExecuteDeleteAsync();
 await _db.Clientes.ExecuteDeleteAsync();
 await tx.CommitAsync();
 _lastSeedTag = null; // resetear tag al limpiar
 _logger.LogInformation("DataSeeder: datos de dominio eliminados correctamente.");
 }
 catch (Exception ex)
 {
 await tx.RollbackAsync();
 _logger.LogError(ex, "DataSeeder: error al eliminar datos de dominio.");
 throw;
 }
 }

 // Eliminar solo el último batch insertado por el seeder usando el tag en memoria
 public async Task RemoveLastSeedAsync()
 {
 if (string.IsNullOrWhiteSpace(_lastSeedTag))
 {
 _logger.LogWarning("RemoveLastSeed: no hay tag de seed reciente en memoria.");
 return;
 }
 var tag = _lastSeedTag!;
 await using var tx = await _db.Database.BeginTransactionAsync();
 try
 {
 //1) Consultas del batch (cascadeará a Detalles)
 await _db.Consultas.Where(c => c.Observaciones != null && EF.Functions.Like(c.Observaciones!, $"%{tag}%"))
 .ExecuteDeleteAsync();

 //2) Servicios del batch (cascadeará a Detalles restantes)
 await _db.Servicios.Where(s => EF.Functions.Like(s.Nombre, $"%{tag}%")).ExecuteDeleteAsync();

 //3) Mascotas del batch (cascadeará a Consultas restantes de esas mascotas)
 await _db.Mascotas.Where(m => EF.Functions.Like(m.Nombre, $"%{tag}%")).ExecuteDeleteAsync();

 //4) Veterinarios del batch (cascadeará a Consultas restantes de esos vets)
 await _db.Veterinarios.Where(v => (v.Matricula != null && EF.Functions.Like(v.Matricula!, $"%{tag}%")) ||
 (v.Email != null && EF.Functions.Like(v.Email!, $"%{tag}%")))
 .ExecuteDeleteAsync();

 //5) Clientes del batch (cascadeará a Mascotas -> Consultas)
 await _db.Clientes.Where(c => c.Email != null && EF.Functions.Like(c.Email!, $"%{tag}%")).ExecuteDeleteAsync();

 await tx.CommitAsync();
 _logger.LogInformation("RemoveLastSeed: datos con tag {Tag} eliminados.", tag);
 // limpiar tag para evitar doble borrado accidental
 _lastSeedTag = null;
 }
 catch (Exception ex)
 {
 await tx.RollbackAsync();
 _logger.LogError(ex, "RemoveLastSeed: error al eliminar el último batch (tag {Tag}).", tag);
 throw;
 }
 }

 // Eliminar todos los datos: dominio + identidad (usuarios, roles)
 public async Task ClearAllDataAsync()
 {
 //1) Borrar dominio primero
 await ClearDomainDataAsync();

 //2) Borrar identidad (usuarios y roles)
 try
 {
 // Usuarios primero
 var users = await _userManager.Users.ToListAsync();
 foreach (var u in users)
 {
 var res = await _userManager.DeleteAsync(u);
 if (!res.Succeeded)
 {
 foreach (var e in res.Errors)
 _logger.LogWarning("ClearAllData: no se pudo eliminar usuario {User}: {Code} - {Desc}", u.Email, e.Code, e.Description);
 }
 }

 // Roles después
 var roles = await _roleManager.Roles.ToListAsync();
 foreach (var r in roles)
 {
 var res = await _roleManager.DeleteAsync(r);
 if (!res.Succeeded)
 {
 foreach (var e in res.Errors)
 _logger.LogWarning("ClearAllData: no se pudo eliminar rol {Role}: {Code} - {Desc}", r.Name, e.Code, e.Description);
 }
 }
 _logger.LogInformation("DataSeeder: identidad eliminada correctamente.");
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "DataSeeder: error al eliminar identidad.");
 throw;
 }
 }

 public async Task SeedAsync()
 {
 try
 {
 await SeedIdentityAsync();

 const int desiredPerEntity =50; // límite superior por entidad
 var rnd = new Random();
 var tag = NewSeedTag();

 // Contadores actuales
 var clientesCount = await _db.Clientes.CountAsync();
 var mascotasCount = await _db.Mascotas.CountAsync();
 var vetsCount = await _db.Veterinarios.CountAsync();
 var serviciosCount = await _db.Servicios.CountAsync();
 var consultasCount = await _db.Consultas.CountAsync();

 int needClientes = Math.Max(0, desiredPerEntity - clientesCount);
 int needMascotas = Math.Max(0, desiredPerEntity - mascotasCount);
 int needVets = Math.Max(0, desiredPerEntity - vetsCount);
 int needServicios = Math.Max(0, desiredPerEntity - serviciosCount);
 int needConsultas = Math.Max(0, desiredPerEntity - consultasCount);

 if (needClientes + needMascotas + needVets + needServicios + needConsultas ==0)
 {
 _logger.LogInformation("DataSeeder: no se requieren datos adicionales.");
 return;
 }

 // HashSets para evitar duplicados en campos clave
 var existingClienteEmails = new HashSet<string>(await _db.Clientes.Where(c => c.Email != null).Select(c => c.Email!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingVetMatriculas = new HashSet<string>(await _db.Veterinarios.Where(v => v.Matricula != null).Select(v => v.Matricula!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingVetEmails = new HashSet<string>(await _db.Veterinarios.Where(v => v.Email != null).Select(v => v.Email!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingServicioNames = new HashSet<string>(await _db.Servicios.Select(s => s.Nombre).ToListAsync(), StringComparer.OrdinalIgnoreCase);

 string NextUnique(HashSet<string> set, Func<string> generator)
 {
 for (int i =0; i <10000; i++)
 {
 var value = generator();
 if (!set.Contains(value))
 {
 set.Add(value);
 return value;
 }
 }
 // fallback con GUID para garantizar unicidad extrema
 var guid = Guid.NewGuid().ToString("N");
 var fallback = generator() + "-" + guid;
 set.Add(fallback);
 return fallback;
 }

 //1) Clientes
 string[] nombres = ["Ana","Luis","María","Juan","Sofía","Carla","Diego","Laura","Andrés","Marta","Pedro","Lucía","Valentina","Mateo","Camila"]; 
 string[] apellidos = ["Pérez","Gómez","Fernández","Rodríguez","López","García","Suárez","Sosa","Paz","Díaz"]; 
 var newClientes = new List<Cliente>(needClientes);
 for (int i =1; i <= needClientes; i++)
 {
 var nombre = nombres[rnd.Next(nombres.Length)];
 var apellido = apellidos[rnd.Next(apellidos.Length)];
 var emailBase = $"{nombre.ToLower()}.{apellido.ToLower()}.{clientesCount + i}";
 var email = NextUnique(existingClienteEmails, () => $"{emailBase}+{tag}@example.com");
 var telefono = $"555-{1000 + clientesCount + i:D4}";
 newClientes.Add(new Cliente
 {
 Nombre = nombre,
 Apellido = apellido,
 Email = email,
 Telefono = telefono,
 Direccion = $"Calle {clientesCount + i}"
 });
 }
 _db.Clientes.AddRange(newClientes);

 //2) Mascotas
 string[] especies = ["Perro", "Gato", "Ave", "Conejo", "Tortuga"]; 
 string[] razas = ["Labrador", "Siames", "Canario", "Mini Lop", "Oreada"]; 
 var allClientesIds = await _db.Clientes.AsNoTracking().Select(c => c.Id).ToListAsync();
 var newMascotas = new List<Mascota>(needMascotas);
 for (int i =1; i <= needMascotas; i++)
 {
 var nombreMascota = i %2 ==0 ? $"Fido{mascotasCount + i}-{tag}" : $"Mishi{mascotasCount + i}-{tag}";
 var especie = especies[(i -1) % especies.Length];
 var raza = razas[(i -1) % razas.Length];
 var fechaNac = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-new Random().Next(1,15)).AddDays(-new Random().Next(0,365)));
 var mascota = new Mascota
 {
 Nombre = nombreMascota,
 Especie = especie,
 Raza = raza,
 FechaNacimiento = fechaNac
 };
 if (allClientesIds.Count >0)
 {
 mascota.ClienteId = allClientesIds[new Random().Next(allClientesIds.Count)];
 }
 else if (newClientes.Count >0)
 {
 mascota.Cliente = newClientes[new Random().Next(newClientes.Count)];
 }
 newMascotas.Add(mascota);
 }
 _db.Mascotas.AddRange(newMascotas);

 //3) Veterinarios
 var newVets = new List<Veterinario>(needVets);
 for (int i =1; i <= needVets; i++)
 {
 var nombre = nombres[new Random().Next(nombres.Length)];
 var apellido = apellidos[new Random().Next(apellidos.Length)];
 var matricula = NextUnique(existingVetMatriculas, () => $"VET-{vetsCount + i:000}-{tag}");
 var email = NextUnique(existingVetEmails, () => $"{nombre.ToLower()}.{apellido.ToLower()}.{vetsCount + i}+{tag}@example.com");
 newVets.Add(new Veterinario
 {
 Nombre = nombre,
 Apellido = apellido,
 Matricula = matricula,
 Email = email,
 Telefono = $"555-11{(vetsCount + i):00}"
 });
 }
 _db.Veterinarios.AddRange(newVets);

 //4) Servicios (nombres únicos)
 var newServicios = new List<Servicio>(needServicios);
 for (int i =1; i <= needServicios; i++)
 {
 var n = serviciosCount + i;
 var baseNames = new[]{
 "Consulta general","Vacunación antirrábica","Desparasitación","Corte de uñas","Baño sanitario","Limpieza dental",
 "Radiografía","Ecografía","Análisis de sangre","Colocación de microchip","Esterilización","Cirugía menor",
 "Consulta de urgencia","Consulta a domicilio","Control posoperatorio","Certificado de salud"
 };
 var baseName = baseNames[(i-1) % baseNames.Length];
 var nombre = NextUnique(existingServicioNames, () => $"{baseName}-{n}-{tag}");
 newServicios.Add(new Servicio { Nombre = nombre, Descripcion = baseName, CostoBase =10 + (n %50) });
 }
 _db.Servicios.AddRange(newServicios);

 await _db.SaveChangesAsync(); // asegurar Ids para relaciones

 //5) Consultas + detalles + totales
 if (needConsultas >0)
 {
 var mascotaIds = await _db.Mascotas.Select(m => m.Id).ToListAsync();
 var vetIds = await _db.Veterinarios.Select(v => v.Id).ToListAsync();
 var srvList = await _db.Servicios.Select(s => new { s.Id, s.CostoBase }).ToListAsync();
 if (mascotaIds.Count ==0 || vetIds.Count ==0 || srvList.Count ==0)
 {
 _logger.LogWarning("DataSeeder: no hay suficientes datos relacionados para crear Consultas.");
 }
 else
 {
 var newConsultas = new List<Consulta>(needConsultas);
 var newDetalles = new List<DetalleConsulta>(needConsultas);
 for (int i =1; i <= needConsultas; i++)
 {
 var consulta = new Consulta
 {
 Fecha = DateTime.UtcNow.AddDays(-i),
 MascotaId = mascotaIds[i % mascotaIds.Count],
 VeterinarioId = vetIds[i % vetIds.Count],
 Observaciones = $"Consulta auto-seed {consultasCount + i} | tag:{tag}",
 Total =0m
 };
 newConsultas.Add(consulta);
 var srv = srvList[i % srvList.Count];
 var det = new DetalleConsulta
 {
 Consulta = consulta,
 ServicioId = srv.Id,
 Cantidad =1,
 PrecioUnitario = srv.CostoBase,
 Subtotal = srv.CostoBase
 };
 newDetalles.Add(det);
 consulta.Total = det.Subtotal;
 }
 _db.Consultas.AddRange(newConsultas);
 _db.DetallesConsulta.AddRange(newDetalles);
 await _db.SaveChangesAsync();
 }
 }

 _lastSeedTag = tag;
 _logger.LogInformation("DataSeeder: seeding completado exitosamente. tag {Tag}", tag);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "DataSeeder: error durante el seeding. Continuando sin interrumpir la aplicación.");
 }
 }

 private async Task SeedIdentityAsync()
 {
 try
 {
 const string adminRole = "Admin";
 const string userRole = "User";
 const string adminEmail = "admin@petcare.local";
 const string adminPassword = "P@ssw0rd!23";

 if (!await _roleManager.RoleExistsAsync(adminRole))
 {
 await _roleManager.CreateAsync(new IdentityRole(adminRole));
 }
 if (!await _roleManager.RoleExistsAsync(userRole))
 {
 await _roleManager.CreateAsync(new IdentityRole(userRole));
 }

 var admin = await _userManager.FindByEmailAsync(adminEmail);
 if (admin == null)
 {
 admin = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
 var createResult = await _userManager.CreateAsync(admin, adminPassword);
 if (createResult.Succeeded)
 {
 await _userManager.AddToRoleAsync(admin, adminRole);
 }
 else
 {
 // Loguear errores de creación sin lanzar
 foreach (var err in createResult.Errors)
 {
 // Evitar fallar por correo ya usado
 if (!string.Equals(err.Code, "DuplicateEmail", StringComparison.OrdinalIgnoreCase))
 _logger.LogWarning("SeedIdentity: {Code} - {Desc}", err.Code, err.Description);
 }
 }
 }
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "SeedIdentity: error creando identidad inicial.");
 }
 }

 // Eliminar solo Clientes (y sus dependencias: Mascotas y Consultas)
 public async Task ClearClientesAsync()
 {
 await using var tx = await _db.Database.BeginTransactionAsync();
 try
 {
 //1) Obtener mascotas afectadas (de todos los clientes)
 var mascotaIds = await _db.Mascotas.Select(m => m.Id).ToListAsync();

 //2) Borrar consultas de esas mascotas (cascadeará a DetallesConsulta)
 if (mascotaIds.Count >0)
 {
 await _db.Consultas.Where(c => mascotaIds.Contains(c.MascotaId)).ExecuteDeleteAsync();
 }

 //3) Borrar mascotas de clientes
 await _db.Mascotas.ExecuteDeleteAsync();

 //4) Borrar clientes
 await _db.Clientes.ExecuteDeleteAsync();

 await tx.CommitAsync();
 _lastSeedTag = null; // resetear tag al limpiar clientes
 _logger.LogInformation("ClearClientes: clientes y dependencias eliminados correctamente.");
 }
 catch (Exception ex)
 {
 await tx.RollbackAsync();
 _logger.LogError(ex, "ClearClientes: error al eliminar clientes.");
 throw;
 }
 }

 // Sembrar exactamente N registros únicos por entidad de dominio
 public async Task SeedSampleAsync(int countPerEntity)
 {
 if (countPerEntity <=0) return;
 try
 {
 var tag = NewSeedTag();
 // HashSets para evitar duplicados
 var existingClienteEmails = new HashSet<string>(await _db.Clientes.Where(c => c.Email != null).Select(c => c.Email!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingVetMatriculas = new HashSet<string>(await _db.Veterinarios.Where(v => v.Matricula != null).Select(v => v.Matricula!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingVetEmails = new HashSet<string>(await _db.Veterinarios.Where(v => v.Email != null).Select(v => v.Email!).ToListAsync(), StringComparer.OrdinalIgnoreCase);
 var existingServicioNames = new HashSet<string>(await _db.Servicios.Select(s => s.Nombre).ToListAsync(), StringComparer.OrdinalIgnoreCase);

 string NextUnique(HashSet<string> set, Func<string> generator)
 {
 for (int i =0; i <10000; i++)
 {
 var value = generator();
 if (!set.Contains(value)) { set.Add(value); return value; }
 }
 var guid = Guid.NewGuid().ToString("N");
 var fb = generator() + "-" + guid;
 set.Add(fb);
 return fb;
 }

 var rnd = new Random();
 string[] nombres = ["Ana","Luis","María","Juan","Sofía","Carla","Diego","Laura","Andrés","Marta","Pedro","Lucía","Valentina","Mateo","Camila","Pablo","Daniela","Javier","Florencia","Agustín"]; 
 string[] apellidos = ["Pérez","Gómez","Fernández","Rodríguez","López","García","Suárez","Sosa","Paz","Díaz","Ramírez","Romero","Domínguez","Arias","Peralta"]; 
 string[] especies = ["Perro", "Gato", "Ave", "Conejo", "Tortuga"]; 
 string[] razas = ["Labrador", "Siames", "Canario", "Mini Lop", "Oreada","Bulldog","Persa","Caniche","Mestizo"]; 

 // Clientes
 var newClientes = new List<Cliente>(countPerEntity);
 for (int i =1; i <= countPerEntity; i++)
 {
 var nombre = nombres[(i-1) % nombres.Length];
 var apellido = apellidos[(i-1) % apellidos.Length];
 var email = NextUnique(existingClienteEmails, () => $"{nombre.ToLower()}.{apellido.ToLower()}.{i}+{tag}@example.com");
 newClientes.Add(new Cliente
 {
 Nombre = nombre,
 Apellido = apellido,
 Email = email,
 Telefono = $"555-{7000+i:0000}",
 Direccion = $"Calle {100+i}"
 });
 }
 _db.Clientes.AddRange(newClientes);
 await _db.SaveChangesAsync();
 var clienteIds = await _db.Clientes.Select(c => c.Id).ToListAsync();

 // Mascotas
 var mascotaNombres = new[]{"Fido","Luna","Rocky","Nala","Coco","Toby","Simba","Kira","Max","Nina","Bruno","Lola","Milo","Maya","Jack","Mia"};
 var newMascotas = new List<Mascota>(countPerEntity);
 for (int i =1; i <= countPerEntity; i++)
 {
 var nombreMascota = $"{mascotaNombres[(i-1)%mascotaNombres.Length]}-{tag}";
 newMascotas.Add(new Mascota
 {
 Nombre = nombreMascota,
 Especie = especies[(i -1) % especies.Length],
 Raza = razas[(i -1) % razas.Length],
 FechaNacimiento = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-2 - (i%8)).AddDays(-(i%25))),
 ClienteId = clienteIds[(i-1)%clienteIds.Count]
 });
 }
 _db.Mascotas.AddRange(newMascotas);
 await _db.SaveChangesAsync();
 var mascotaIds = await _db.Mascotas.Select(m => m.Id).ToListAsync();

 // Veterinarios
 var newVets = new List<Veterinario>(countPerEntity);
 for (int i =1; i <= countPerEntity; i++)
 {
 var nombre = nombres[(i+2) % nombres.Length];
 var apellido = apellidos[(i+3) % apellidos.Length];
 var matricula = NextUnique(existingVetMatriculas, () => $"VET-{i:000}-{tag}");
 var email = NextUnique(existingVetEmails, () => $"{nombre.ToLower()}.{apellido.ToLower()}.{i}+{tag}@vet.local");
 newVets.Add(new Veterinario { Nombre = nombre, Apellido = apellido, Matricula = matricula, Email = email, Telefono = $"555-8{i:000}" });
 }
 _db.Veterinarios.AddRange(newVets);
 await _db.SaveChangesAsync();
 var vetIds = await _db.Veterinarios.Select(v => v.Id).ToListAsync();

 // Servicios (16 realistas, se reutilizan con sufijo + tag para unicidad)
 var serviciosBase = new[]{
 "Consulta general","Vacunación antirrábica","Desparasitación","Corte de uñas","Baño sanitario","Limpieza dental",
 "Radiografía","Ecografía","Análisis de sangre","Colocación de microchip","Esterilización","Cirugía menor",
 "Consulta de urgencia","Consulta a domicilio","Control posoperatorio","Certificado de salud"
 };
 var newServicios = new List<Servicio>(countPerEntity);
 for (int i =1; i <= countPerEntity; i++)
 {
 var baseName = serviciosBase[(i-1)%serviciosBase.Length];
 var nombreSrv = NextUnique(existingServicioNames, () => $"{baseName}-{i}-{tag}");
 newServicios.Add(new Servicio { Nombre = nombreSrv, Descripcion = baseName, CostoBase =10 + (i%50) });
 }
 _db.Servicios.AddRange(newServicios);
 await _db.SaveChangesAsync();
 var servicios = await _db.Servicios.Select(s => new { s.Id, s.CostoBase }).ToListAsync();

 // Consultas + DetalleConsulta (1 por consulta), un día distinto por mascota
 var newConsultas = new List<Consulta>(countPerEntity);
 var newDetalles = new List<DetalleConsulta>(countPerEntity);
 for (int i =1; i <= countPerEntity; i++)
 {
 var consulta = new Consulta
 {
 Fecha = DateTime.UtcNow.Date.AddDays(-i),
 MascotaId = mascotaIds[(i-1)%mascotaIds.Count],
 VeterinarioId = vetIds[(i-1)%vetIds.Count],
 Observaciones = $"Consulta muestra {i} | tag:{tag}",
 Total =0m
 };
 newConsultas.Add(consulta);
 var srv = servicios[(i-1)%servicios.Count];
 var det = new DetalleConsulta
 {
 Consulta = consulta,
 ServicioId = srv.Id,
 Cantidad =1,
 PrecioUnitario = srv.CostoBase,
 Subtotal = srv.CostoBase
 };
 consulta.Total = det.Subtotal;
 newDetalles.Add(det);
 }
 _db.Consultas.AddRange(newConsultas);
 _db.DetallesConsulta.AddRange(newDetalles);
 await _db.SaveChangesAsync();

 _lastSeedTag = tag;
 _logger.LogInformation("DataSeeder: SeedSampleAsync({Count}) completado. tag {Tag}", countPerEntity, tag);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "DataSeeder: error en SeedSampleAsync.");
 throw;
 }
 }

 // Genera un set realista de tamaño variable (>=16) por entidad
 public async Task SeedSampleRealisticAsync(int countPerEntity)
 {
 if (countPerEntity <=0) return;
 try
 {
 var tag = NewSeedTag();
 // Clientes (16 nombres realistas, se expanden si countPerEntity >16)
 var clientesData = new (string Nombre,string Apellido,string Email,string Tel,string Dir)[]
 {
 ("Ana","Pérez","ana.perez","555-1001","Av. Siempre Viva123"),
 ("Luis","Gómez","luis.gomez","555-1002","Calle San Martín450"),
 ("María","Fernández","maria.fernandez","555-1003","Belgrano785"),
 ("Juan","Rodríguez","juan.rodriguez","555-1004","Sarmiento220"),
 ("Carla","López","carla.lopez","555-1005","Mitre990"),
 ("Diego","García","diego.garcia","555-1006","Independencia150"),
 ("Sofía","Rivas","sofia.rivas","555-1007","Alsina310"),
 ("Matías","Suárez","matias.suarez","555-1008","Lavalle512"),
 ("Laura","Silva","laura.silva","555-1009","Ituzaingó77"),
 ("Andrés","Paz","andres.paz","555-1010","25 de Mayo200"),
 ("Marta","Sosa","marta.sosa","555-1011","Av. Libertad350"),
 ("Pedro","Díaz","pedro.diaz","555-1012","Urquiza95"),
 ("Lucía","Romero","lucia.romero","555-1013","Pueyrredón60"),
 ("Valentina","Arias","valentina.arias","555-1014","Rivadavia430"),
 ("Mateo","Peralta","mateo.peralta","555-1015","Dorrego18"),
 ("Camila","Domínguez","camila.dominguez","555-1016","Godoy Cruz275")
 };
 var clientes = new List<Cliente>();
 for (int i =0; i < countPerEntity; i++)
 {
 var d = clientesData[i % clientesData.Length];
 clientes.Add(new Cliente { Nombre = d.Nombre, Apellido = d.Apellido, Email = $"{d.Email}+{tag}@example.com", Telefono = d.Tel, Direccion = d.Dir });
 }
 _db.Clientes.AddRange(clientes);
 await _db.SaveChangesAsync();

 // Veterinarios (16)
 var vetBase = new (string Nombre,string Apellido)[]
 {
 ("Sofía","Rivas"),("Matías","Suárez"),("Laura","Silva"),("Andrés","Paz"),("Marta","Sosa"),("Pedro","Díaz"),
 ("Pablo","Ramírez"),("Daniela","Molina"),("Javier","Torres"),("Florencia","Acosta"),("Agustín","Ibarra"),
 ("Marcos","Vega"),("Elena","Navarro"),("Fernando","Cabrera"),("Carolina","Luna"),("Gonzalo","Salas")
 };
 var veterinarios = new List<Veterinario>();
 for (int i =0; i < countPerEntity; i++)
 {
 var v = vetBase[i % vetBase.Length];
 veterinarios.Add(new Veterinario { Nombre = v.Nombre, Apellido = v.Apellido, Matricula = $"VET-{(i+1):000}-{tag}", Email = $"{v.Nombre.ToLower()}.{v.Apellido.ToLower()}+{tag}@vet.local", Telefono = $"555-20{(i+1):00}" });
 }
 _db.Veterinarios.AddRange(veterinarios);
 await _db.SaveChangesAsync();

 // Servicios (16)
 var serviciosNombres = new[]{
 "Consulta general","Vacunación antirrábica","Desparasitación","Corte de uñas","Baño sanitario","Limpieza dental",
 "Radiografía","Ecografía","Análisis de sangre","Colocación de microchip","Esterilización","Cirugía menor",
 "Consulta de urgencia","Consulta a domicilio","Control posoperatorio","Certificado de salud"
 };
 var servicios = new List<Servicio>();
 for (int i =0; i < countPerEntity; i++)
 {
 var baseName = serviciosNombres[i % serviciosNombres.Length];
 servicios.Add(new Servicio { Nombre = $"{baseName}-{tag}", Descripcion = baseName, CostoBase =12 + (i%40) });
 }
 _db.Servicios.AddRange(servicios);
 await _db.SaveChangesAsync();

 // Mascotas (16)1 por cliente, nombres realistas
 var mascotaNombres = new[]{"Fido","Luna","Rocky","Nala","Coco","Toby","Simba","Kira","Max","Nina","Bruno","Lola","Milo","Maya","Jack","Mia"};
 var mascotas = new List<Mascota>();
 var clienteIds = await _db.Clientes.Select(c => c.Id).ToListAsync();
 for (int i =0; i < countPerEntity; i++)
 {
 mascotas.Add(new Mascota {
 Nombre = $"{mascotaNombres[i % mascotaNombres.Length]}-{tag}",
 Especie = (i%2==0?"Perro":"Gato"),
 Raza = (i%2==0?"Mestizo":"Siames"),
 FechaNacimiento = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1 - (i%7)).AddDays(-(i%20))),
 ClienteId = clienteIds[i % clienteIds.Count]
 });
 }
 _db.Mascotas.AddRange(mascotas);
 await _db.SaveChangesAsync();

 // Consultas (16) + DetalleConsulta,1 por mascota y día único
 var mascotaIds = await _db.Mascotas.Select(m => m.Id).ToListAsync();
 var servicioList = await _db.Servicios.ToListAsync();
 var vetIds = await _db.Veterinarios.Select(v => v.Id).ToListAsync();
 for (int i =0; i < countPerEntity; i++)
 {
 var consulta = new Consulta {
 Fecha = DateTime.UtcNow.Date.AddDays(-i),
 MascotaId = mascotaIds[i % mascotaIds.Count],
 VeterinarioId = vetIds[i % vetIds.Count],
 Observaciones = $"Control general | tag:{tag}",
 Total =0m
 };
 _db.Consultas.Add(consulta);
 await _db.SaveChangesAsync();
 var srv = servicioList[i % servicioList.Count];
 var det = new DetalleConsulta {
 ConsultaId = consulta.Id,
 ServicioId = srv.Id,
 Cantidad =1,
 PrecioUnitario = srv.CostoBase,
 Subtotal = srv.CostoBase
 };
 _db.DetallesConsulta.Add(det);
 consulta.Total = det.Subtotal;
 await _db.SaveChangesAsync();
 }

 _lastSeedTag = tag;
 _logger.LogInformation("DataSeeder: SeedSampleRealisticAsync({Count}) completado. tag {Tag}", countPerEntity, tag);
 }
 catch (Exception ex)
 {
 _logger.LogError(ex, "DataSeeder: error en SeedSampleRealisticAsync.");
 throw;
 }
 }
}
