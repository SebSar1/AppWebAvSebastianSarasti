using MicroserviceSongControllerV5.Interfaces;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

public sealed class SongService(ISongRepository repository) : ISongService
{
    public Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.GetByIdAsync(id, cancellationToken);
    }

    public Task<Song> CreateAsync(SongRequest request, CancellationToken cancellationToken)
    {
        var song = new Song
        {
            SONG_NAME = request.SONG_NAME,
            SONG_PATH = request.SONG_PATH,
            PLAYS = request.PLAYS
        };

        return repository.AddAsync(song, cancellationToken);
    }

    public async Task<Song?> UpdateAsync(
        int id,
        SongRequest request,
        CancellationToken cancellationToken)
    {
        var song = await repository.GetByIdAsync(id, cancellationToken);
        if (song is null)
        {
            return null;
        }

        song.SONG_NAME = request.SONG_NAME;
        song.SONG_PATH = request.SONG_PATH;
        song.PLAYS = request.PLAYS;

        await repository.SaveChangesAsync(cancellationToken);
        return song;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var song = await repository.GetByIdAsync(id, cancellationToken);
        if (song is null)
        {
            return false;
        }

        repository.Remove(song);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
