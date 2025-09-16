using Microsoft.EntityFrameworkCore;
using Lab4UlisesSoto.Models;
using Lab4UlisesSoto.Repositories.Interfaces;
using Lab4UlisesSoto.Repositories.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();

// Configurar Entity Framework con MySQL - CAMBIO DE CONTEXTO
builder.Services.AddDbContext<tiendadbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// Registro de repositorios (agregamos estos)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();

// Registro del patrón Unit of Work (agregamos esto)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Configurar Swagger/OpenAPI (mantener igual que LAB3)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "LAB4 TuNombre - TiendaDB API", 
        Version = "v1",
        Description = "API con Unit of Work y Repository Pattern"
    });
});

var app = builder.Build();

// Configurar el pipeline (igual que LAB3)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TiendaDB API v1");
        c.RoutePrefix = "swagger";
    });
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllers();
app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
