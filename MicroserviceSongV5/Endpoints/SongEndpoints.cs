using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Endpoints;

public static class SongEndpoints
{
    public static RouteGroupBuilder MapSongEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/songs")
            .WithTags("Songs");

        group.MapGet("/", async (SongDbContext db, CancellationToken cancellationToken) =>
                Results.Ok(await db.Songs.AsNoTracking().ToListAsync(cancellationToken)))
            .WithName("GetSongs")
            .WithSummary("Consulta todas las canciones.");

        group.MapGet("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
            {
                var song = await db.Songs.AsNoTracking()
                    .FirstOrDefaultAsync(item => item.ID_SONG == id, cancellationToken);

                return song is null ? Results.NotFound() : Results.Ok(song);
            })
            .WithName("GetSongById")
            .WithSummary("Consulta una canción por su identificador.");

        group.MapPost("/", async (SongRequest request, SongDbContext db, CancellationToken cancellationToken) =>
            {
                var validation = ValidateRequest(request);
                if (validation is not null)
                {
                    return validation;
                }

                var song = new Song
                {
                    SONG_NAME = request.SONG_NAME,
                    SONG_PATH = request.SONG_PATH,
                    PLAYS = request.PLAYS
                };

                // SQL Server asigna ID_SONG al insertar la nueva canción.
                db.Songs.Add(song);
                await db.SaveChangesAsync(cancellationToken);

                return Results.Created($"/api/songs/{song.ID_SONG}", song);
            })
            .WithName("CreateSong")
            .WithSummary("Crea una canción.");

        group.MapPut("/{id:int}", async (
                int id,
                SongRequest request,
                SongDbContext db,
                CancellationToken cancellationToken) =>
            {
                var validation = ValidateRequest(request);
                if (validation is not null)
                {
                    return validation;
                }

                var song = await db.Songs.FindAsync([id], cancellationToken);
                if (song is null)
                {
                    return Results.NotFound();
                }

                song.SONG_NAME = request.SONG_NAME;
                song.SONG_PATH = request.SONG_PATH;
                song.PLAYS = request.PLAYS;

                await db.SaveChangesAsync(cancellationToken);
                return Results.NoContent();
            })
            .WithName("UpdateSong")
            .WithSummary("Actualiza una canción existente.");

        group.MapDelete("/{id:int}", async (int id, SongDbContext db, CancellationToken cancellationToken) =>
            {
                var song = await db.Songs.FindAsync([id], cancellationToken);
                if (song is null)
                {
                    return Results.NotFound();
                }

                db.Songs.Remove(song);
                await db.SaveChangesAsync(cancellationToken);
                return Results.NoContent();
            })
            .WithName("DeleteSong")
            .WithSummary("Elimina una canción.");

        return group;
    }

    private static IResult? ValidateRequest(SongRequest request)
    {
        var validationResults = new List<ValidationResult>();
        if (Validator.TryValidateObject(
                request,
                new ValidationContext(request),
                validationResults,
                validateAllProperties: true))
        {
            return null;
        }

        var errors = validationResults
            .SelectMany(result => result.MemberNames.Select(member => new
            {
                Member = member,
                Message = result.ErrorMessage ?? "El valor no es válido."
            }))
            .GroupBy(error => error.Member)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());

        return Results.ValidationProblem(errors);
    }
}
