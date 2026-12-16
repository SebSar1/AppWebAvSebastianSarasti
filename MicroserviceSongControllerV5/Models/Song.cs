namespace MicroserviceSongControllerV5.Models;

/// <summary>Entidad mapeada exactamente a la tabla dbo.TBL_SONG.</summary>
public sealed class Song
{
    public int ID_SONG { get; set; }

    public string SONG_NAME { get; set; } = string.Empty;

    public string SONG_PATH { get; set; } = string.Empty;

    public int? PLAYS { get; set; }
}
