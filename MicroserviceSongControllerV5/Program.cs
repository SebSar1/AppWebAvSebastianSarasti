using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Repositories;
using MicroserviceSongControllerV5.Services;

var builder = WebApplication.CreateBuilder(args);

// Registra el contexto por solicitud y las capas de acceso a datos y negocio.
var connectionString = builder.Configuration.GetConnectionString("SongDatabase")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión SongDatabase.");
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<ISongService, SongService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
