using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongV5.Models;

/// <summary>Datos editables de una canción; la clave se genera en SQL Server.</summary>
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
