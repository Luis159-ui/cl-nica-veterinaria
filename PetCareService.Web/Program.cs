using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PetCareService.Infrastructure.Data;
using PetCareService.Infrastructure.Repositories;
using PetCareService.Domain.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// EF Core + SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Server=(localdb)\\MSSQLLocalDB;Database=PetCareDb;Trusted_Connection=True;MultipleActiveResultSets=true";
builder.Services.AddDbContext<PetCareDbContext>(options => options.UseSqlServer(connectionString));

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
 options.SignIn.RequireConfirmedAccount = false;
})
 .AddRoles<IdentityRole>()
 .AddEntityFrameworkStores<PetCareDbContext>()
 .AddDefaultUI();

builder.Services.ConfigureApplicationCookie(o =>
{
 o.LoginPath = "/Identity/Account/Login";
 o.LogoutPath = "/Identity/Account/Logout";
 o.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// Requerir autenticación por defecto (fallback)
builder.Services.AddAuthorization(options =>
{
 options.FallbackPolicy = new AuthorizationPolicyBuilder()
 .RequireAuthenticatedUser()
 .Build();
});

// AutoMapper
builder.Services.AddAutoMapper(typeof(PetCareService.Web.Profiles.MappingProfile));
 
// UoW
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Seeder
builder.Services.AddScoped<PetCareService.Infrastructure.Seeding.DataSeeder>();

// Razor Pages y MVC
builder.Services.AddControllersWithViews(o =>
{
 // Evitar que los tipos referencia no anulables sean tratados como [Required]
 o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
builder.Services.AddRazorPages(options =>
{
 // Permitir anónimo a todas las páginas del área Identity
 options.Conventions.AllowAnonymousToAreaFolder("Identity", "/");
}).AddMvcOptions(o =>
{
 o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Flags de configuración
var seedEnabled = builder.Configuration.GetValue<bool>("Seed:Enabled", true);
var clearOnStartup = builder.Configuration.GetValue<bool>("Seed:ClearOnStartup", false);
var seedRealistic = builder.Configuration.GetValue<bool>("Seed:Realistic6", false);
var seedSamplePerEntity = builder.Configuration.GetValue<int>("Seed:SamplePerEntity",0);

var app = builder.Build();

// Run migrations y operaciones al iniciar
using (var scope = app.Services.CreateScope())
{
 var db = scope.ServiceProvider.GetRequiredService<PetCareDbContext>();
 await db.Database.MigrateAsync();
 var seeder = scope.ServiceProvider.GetRequiredService<PetCareService.Infrastructure.Seeding.DataSeeder>();
 // Limpiar solo si está explícitamente habilitado por configuración
 if (clearOnStartup)
 {
 await seeder.ClearDomainDataAsync();
 }
 if (seedEnabled)
 {
 await seeder.SeedAsync();
 }
 if (seedRealistic)
 {
 await seeder.SeedSampleRealisticAsync(6);
 }
 if (seedSamplePerEntity >0)
 {
 await seeder.SeedSampleAsync(seedSamplePerEntity);
 }
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
 app.UseExceptionHandler("/Home/Error");
 app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Archivos estáticos accesibles sin autenticación (una sola vez)
app.MapStaticAssets().AllowAnonymous();

// Redirigir raíz al login (o al Panel si ya está autenticado)
app.MapGet("/", (HttpContext http) =>
{
 return Results.Redirect(http.User.Identity?.IsAuthenticated == true ? "/Dashboard" : "/Identity/Account/Login");
}).AllowAnonymous();

app.MapControllerRoute(
 name: "default",
 pattern: "{controller=Home}/{action=Index}/{id?}")
 .WithStaticAssets();

// Identity Razor Pages endpoints
app.MapRazorPages();

app.Run();
