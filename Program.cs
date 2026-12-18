using End2Dev.Etapa2.Models;
using EtapaDosAPI.Config;
using EtapaDosAPI.Models;
using EtapaDosAPI.Repositories;
using EtapaDosAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controladores y documentación Swagger/OpenAPI.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Repositorios explícitos por entidad (reemplaza el registro genérico abierto).
builder.Services.AddScoped<IRepository<HistoriaDeUsuario>, Repository<HistoriaDeUsuario>>();
builder.Services.AddScoped<IRepository<Proyecto>, Repository<Proyecto>>();
builder.Services.AddScoped<IRepository<Colaboracion>, Repository<Colaboracion>>();
builder.Services.AddScoped<IRepository<CriterioDeAceptacion>, Repository<CriterioDeAceptacion>>();


// Servicios de dominio (cada servicio encapsula su repositorio y expone sus reglas).
builder.Services.AddScoped<ProyectosService>();
builder.Services.AddScoped<ColaboracionesService>();
builder.Services.AddScoped<HistoriaDeUsuarioService>();
builder.Services.AddScoped<CriteriosAceptacionService>();

// Conexión a SQL Server mediante Entity Framework Core.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbDev")));

var app = builder.Build();

// Habilita Swagger solo en entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();