using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// CORS configurado una sola vez (Paso A de la hoja)
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        // Para desarrollo pueden usar AllowAnyOrigin()
        // Para producción, especifiquen su URL de Azure: .WithOrigins("https://mi-sitio.azurewebsites.net")
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

// Scalar / OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseHttpsRedirection(); // Paso B - antes de UseCors

app.UseCors(); // Paso B de la hoja - activa el middleware de CORS

// Sirve el index.html y archivos de la carpeta wwwroot
app.UseDefaultFiles();   // busca index.html automáticamente
app.UseStaticFiles();    // sirve todo lo que esté en wwwroot

app.UseAuthorization();

app.MapControllers();

app.Run();