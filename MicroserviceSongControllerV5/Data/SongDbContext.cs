using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

public sealed class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // El mapeo conserva la clave, columnas, tipos y restricciones de la tabla SQL existente.
        modelBuilder.Entity<Song>(entity =>
        {
            entity.ToTable("TBL_SONG", "dbo");
            entity.HasKey(song => song.ID_SONG).HasName("PK_TBL_SONG_MS");

            entity.Property(song => song.ID_SONG)
                .HasColumnName("ID_SONG")
                .HasColumnType("int")
                .UseIdentityColumn();
            entity.Property(song => song.SONG_NAME)
                .HasColumnName("SONG_NAME")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(song => song.SONG_PATH)
                .HasColumnName("SONG_PATH")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255)
                .IsRequired();
            entity.Property(song => song.PLAYS)
                .HasColumnName("PLAYS")
                .HasColumnType("int")
                .IsRequired(false);
        });
    }
}
