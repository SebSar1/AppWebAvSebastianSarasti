using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Interfaces;

public interface ISongService
{
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken);

    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Song> CreateAsync(SongRequest request, CancellationToken cancellationToken);

    Task<Song?> UpdateAsync(int id, SongRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
