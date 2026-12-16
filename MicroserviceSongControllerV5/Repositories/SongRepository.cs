using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public sealed class SongRepository(SongDbContext db) : ISongRepository
{
    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Songs.AsNoTracking().ToListAsync(cancellationToken);
    }

    public Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        // La entidad se mantiene rastreada para permitir actualizarla mediante SaveChangesAsync.
        return db.Songs.FirstOrDefaultAsync(song => song.ID_SONG == id, cancellationToken);
    }

    public async Task<Song> AddAsync(Song song, CancellationToken cancellationToken)
    {
        await db.Songs.AddAsync(song, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return song;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await db.SaveChangesAsync(cancellationToken);
    }

    public void Remove(Song song)
    {
        db.Songs.Remove(song);
    }
}
