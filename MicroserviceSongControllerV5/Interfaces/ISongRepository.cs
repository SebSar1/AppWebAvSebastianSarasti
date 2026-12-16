using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Interfaces;

public interface ISongRepository
{
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken);

    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Song> AddAsync(Song song, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    void Remove(Song song);
}
