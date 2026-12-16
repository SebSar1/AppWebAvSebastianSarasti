using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    /// <summary>
    /// Ad-hoc SQL implementation for dbo.TBL_SONG. No ORM is used.
    /// </summary>
    public class SongRepository : ISongRepository
    {
        private const string ConnectionStringName = "BDD_PoliMusicConnectionString";

        private readonly string _connectionString;
        private bool _disposed;

        public SongRepository()
            : this(ReadConnectionString())
        {
        }

        public SongRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("A SQL Server connection string is required.", "connectionString");
            }

            _connectionString = connectionString;
        }

        public IEnumerable<Song> GetAll()
        {
            const string sql = @"SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                                 FROM dbo.TBL_SONG
                                 ORDER BY ID_SONG";

            var songs = new List<Song>();

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetById(int id)
        {
            const string sql = @"SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS
                                 FROM dbo.TBL_SONG
                                 WHERE ID_SONG = @Id";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapSong(reader) : null;
                }
            }
        }

        public Song Create(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song");
            }

            const string sql = @"INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH, PLAYS)
                                 VALUES (@SongName, @SongPath, @Plays);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                AddSongParameters(command, song);
                connection.Open();

                var newId = Convert.ToInt32(command.ExecuteScalar());
                return GetById(newId);
            }
        }

        public bool Update(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song");
            }

            const string sql = @"UPDATE dbo.TBL_SONG
                                 SET SONG_NAME = @SongName,
                                     SONG_PATH = @SongPath,
                                     PLAYS = @Plays
                                 WHERE ID_SONG = @Id";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = song.IdSong });
                AddSongParameters(command, song);
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = @"DELETE FROM dbo.TBL_SONG WHERE ID_SONG = @Id";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                connection.Open();

                return command.ExecuteNonQuery() > 0;
            }
        }

        public Song RegisterPlay(int id)
        {
            const string sql = @"UPDATE dbo.TBL_SONG
                                 SET PLAYS = ISNULL(PLAYS, 0) + 1
                                 WHERE ID_SONG = @Id";

            using (var connection = new SqlConnection(_connectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                connection.Open();

                return command.ExecuteNonQuery() > 0 ? GetById(id) : null;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            GC.SuppressFinalize(this);
        }

        private static string ReadConnectionString()
        {
            var setting = ConfigurationManager.ConnectionStrings[ConnectionStringName];

            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Connection string '" + ConnectionStringName + "' was not found in Web.config.");
            }

            return setting.ConnectionString;
        }

        private static void AddSongParameters(SqlCommand command, Song song)
        {
            command.Parameters.Add(new SqlParameter("@SongName", SqlDbType.VarChar, 50)
            {
                Value = song.SongName ?? (object)DBNull.Value
            });

            command.Parameters.Add(new SqlParameter("@SongPath", SqlDbType.VarChar, 255)
            {
                Value = song.SongPath ?? (object)DBNull.Value
            });

            command.Parameters.Add(new SqlParameter("@Plays", SqlDbType.Int)
            {
                Value = song.Plays.HasValue ? (object)song.Plays.Value : DBNull.Value
            });
        }

        private static Song MapSong(SqlDataReader reader)
        {
            var playsOrdinal = reader.GetOrdinal("PLAYS");

            return new Song
            {
                IdSong = reader.GetInt32(reader.GetOrdinal("ID_SONG")),
                SongName = reader.GetString(reader.GetOrdinal("SONG_NAME")),
                SongPath = reader.GetString(reader.GetOrdinal("SONG_PATH")),
                Plays = reader.IsDBNull(playsOrdinal) ? (int?)null : reader.GetInt32(playsOrdinal)
            };
        }
    }
}
