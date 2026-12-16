using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

/// <summary>Campos que el cliente puede crear o actualizar; el ID lo genera SQL Server.</summary>
public sealed class SongRequest
{
    [Required]
    [StringLength(50)]
    public string SONG_NAME { get; init; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string SONG_PATH { get; init; } = string.Empty;

    public int? PLAYS { get; init; }
}
