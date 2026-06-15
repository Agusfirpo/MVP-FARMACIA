using Microsoft.EntityFrameworkCore;
using FarmaCerca.Data;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. CONFIGURACIÓN DE SERVICIOS (Dependency Injection)
// =========================================================================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registro de la base de datos relacional simulada en memoria RAM
builder.Services.AddDbContext<FarmaCercaContext>(options =>
    options.UseInMemoryDatabase("FarmaCercaDb"));

// Configuración de la política de CORS para habilitar las respuestas del fetch
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://localhost:7038")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// =========================================================================
// 2. CONFIGURACIÓN DEL PIPELINE DE PETICIONES HTTP (Middlewares)
// =========================================================================

// Redirección HTTPS y manejo de CORS al inicio del pipeline por seguridad
app.UseHttpsRedirection();
app.UseCors();

// Habilitamos el acceso físico y archivos por defecto de la carpeta wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// Entorno de desarrollo: Swagger para documentar y probar endpoints
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// Mapeo automático de los endpoints del controlador de C# (API)
app.MapControllers();

// =========================================================================
// 3. MAPA DE RUTAS LIMPIAS PARA LAS INTERFACES SEPARADAS
// =========================================================================

// Redirecciona la raíz (/) directamente a la interfaz del paciente
app.MapGet("/", async context => context.Response.Redirect("/paciente"));

// Ruta limpia para levantar el HTML del Paciente
app.MapGet("/paciente", async context => {
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync("wwwroot/paciente.html");
});

// Ruta limpia para levantar el HTML de la Farmacia
app.MapGet("/farmacia", async context => {
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync("wwwroot/farmacia.html");
});

// =========================================================================
// 4. INICIALIZADOR DE DATOS SEMILLA (EnsureCreated)
// =========================================================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<FarmaCercaContext>();
    context.Database.EnsureCreated(); // Fuerza a EF Core a poblar el semáforo y pedidos mock
}

// =========================================================================
// 5. ARRANQUE ÚNICO DEL SERVIDOR
// =========================================================================
app.Run();
