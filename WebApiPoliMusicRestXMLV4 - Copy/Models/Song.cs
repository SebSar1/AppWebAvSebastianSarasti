using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>
    /// Represents one row of dbo.TBL_SONG.
    /// </summary>
    [XmlRoot("Song")]
    public class Song
    {
        [XmlElement("IdSong")]
        public int IdSong { get; set; }

        [Required]
        [StringLength(50)]
        [XmlElement("SongName")]
        public string SongName { get; set; }

        [Required]
        [StringLength(255)]
        [XmlElement("SongPath")]
        public string SongPath { get; set; }

        [Range(0, int.MaxValue)]
        [XmlElement("Plays")]
        public int? Plays { get; set; }
    }
}
