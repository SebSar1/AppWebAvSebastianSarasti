using System;
using System.Data;
using System.Data.SqlClient;
using EntityLayer.Ex1;

namespace DAL.Ex1
{
    /// <summary>
    /// Capa de Acceso a Datos: única capa que conoce SQL Server y ADO.NET.
    /// Usa SqlConnection, SqlCommand y SqlDataAdapter con parámetros.
    /// </summary>
    public class VideojuegoDAL
    {
        // Cadena de conexión definida de forma estática (según lo solicitado en el examen).
        private const string CadenaConexion =
            "Data Source=localhost;Initial Catalog=ColeccionJuegosDB;User ID=Sarasti.Sebastian.Ex1;Password=Password123!";

        /// <summary>
        /// Lee todos los registros de la tabla y los retorna en un DataTable.
        /// </summary>
        public DataTable SelectAll()
        {
            DataTable dt = new DataTable();

            string sql = "SELECT ID, TITULO, PLATAFORMA, ANO_LANZAMIENTO, HORAS_JUGADAS, TERMINADO " +
                         "FROM TBL_VIDEOJUEGOS ORDER BY ID";

            using (SqlConnection cn = new SqlConnection(CadenaConexion))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        /// <summary>
        /// Inserta un videojuego y retorna el número de filas afectadas.
        /// </summary>
        public int Insert(Videojuego v)
        {
            int filas = 0;

            string sql = "INSERT INTO TBL_VIDEOJUEGOS (TITULO, PLATAFORMA, ANO_LANZAMIENTO, HORAS_JUGADAS, TERMINADO) " +
                         "VALUES (@TITULO, @PLATAFORMA, @ANO, @HORAS, @TERMINADO)";

            using (SqlConnection cn = new SqlConnection(CadenaConexion))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@TITULO", SqlDbType.VarChar, 100).Value = v.Titulo;
                    cmd.Parameters.Add("@PLATAFORMA", SqlDbType.VarChar, 50).Value = v.Plataforma;
                    cmd.Parameters.Add("@ANO", SqlDbType.Int).Value = v.AnoLanzamiento;
                    cmd.Parameters.Add("@HORAS", SqlDbType.Int).Value = v.HorasJugadas;
                    cmd.Parameters.Add("@TERMINADO", SqlDbType.VarChar, 2).Value = v.Terminado;

                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
            }

            return filas;
        }

        /// <summary>
        /// Actualiza un videojuego existente (identificado por ID).
        /// </summary>
        public int Update(Videojuego v)
        {
            int filas = 0;

            string sql = "UPDATE TBL_VIDEOJUEGOS SET TITULO = @TITULO, PLATAFORMA = @PLATAFORMA, " +
                         "ANO_LANZAMIENTO = @ANO, HORAS_JUGADAS = @HORAS, TERMINADO = @TERMINADO " +
                         "WHERE ID = @ID";

            using (SqlConnection cn = new SqlConnection(CadenaConexion))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@TITULO", SqlDbType.VarChar, 100).Value = v.Titulo;
                    cmd.Parameters.Add("@PLATAFORMA", SqlDbType.VarChar, 50).Value = v.Plataforma;
                    cmd.Parameters.Add("@ANO", SqlDbType.Int).Value = v.AnoLanzamiento;
                    cmd.Parameters.Add("@HORAS", SqlDbType.Int).Value = v.HorasJugadas;
                    cmd.Parameters.Add("@TERMINADO", SqlDbType.VarChar, 2).Value = v.Terminado;
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = v.Id;

                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
            }

            return filas;
        }

        /// <summary>
        /// Elimina un videojuego por su ID.
        /// </summary>
        public int Delete(int id)
        {
            int filas = 0;

            string sql = "DELETE FROM TBL_VIDEOJUEGOS WHERE ID = @ID";

            using (SqlConnection cn = new SqlConnection(CadenaConexion))
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                    cn.Open();
                    filas = cmd.ExecuteNonQuery();
                }
            }

            return filas;
        }
    }
}
