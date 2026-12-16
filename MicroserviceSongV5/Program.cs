using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// DbContext se registra como servicio scoped para cada solicitud HTTP.
var connectionString = builder.Configuration.GetConnectionString("SongDatabase")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión SongDatabase.");
builder.Services.AddDbContext<SongDbContext>(options => options.UseSqlServer(connectionString));

// Swagger descubre y documenta los endpoints Minimal API.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapSongEndpoints();

app.Run();
