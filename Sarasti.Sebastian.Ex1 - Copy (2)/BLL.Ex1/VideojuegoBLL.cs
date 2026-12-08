using System;
using System.Data;
using DAL.Ex1;
using EntityLayer.Ex1;

namespace BLL.Ex1
{
    /// <summary>
    /// Capa de Lógica de Negocio: valida y sirve de puente entre la Web
    /// (presentación) y la DAL. La WebApp NUNCA debe llamar a la DAL directamente.
    /// </summary>
    public class VideojuegoBLL
    {
        private VideojuegoDAL dal = new VideojuegoDAL();

        /// <summary>
        /// Retorna todos los videojuegos como DataTable (para el GridView).
        /// </summary>
        public DataTable Listar()
        {
            return dal.SelectAll();
        }

        /// <summary>
        /// Registra un videojuego nuevo. Retorna las filas afectadas.
        /// </summary>
        public int Insertar(Videojuego v)
        {
            return dal.Insert(v);
        }

        /// <summary>
        /// Modifica un videojuego existente. Retorna las filas afectadas.
        /// </summary>
        public int Actualizar(Videojuego v)
        {
            return dal.Update(v);
        }

        /// <summary>
        /// Elimina un videojuego por ID. Retorna las filas afectadas.
        /// </summary>
        public int Eliminar(int id)
        {
            return dal.Delete(id);
        }

        /// <summary>
        /// Regla de negocio sencilla: valida los datos antes de tocar la base.
        /// Retorna una cadena vacía si todo está correcto, o el mensaje de error.
        /// </summary>
        public string Validar(Videojuego v)
        {
            if (v.Titulo == null || v.Titulo.Trim().Length == 0)
                return "Debe ingresar el título del videojuego.";

            if (v.Titulo.Trim().Length > 100)
                return "El título no puede superar los 100 caracteres.";

            if (v.Plataforma == null || v.Plataforma.Trim().Length == 0)
                return "Debe ingresar la plataforma.";

            if (v.Plataforma.Trim().Length > 50)
                return "La plataforma no puede superar los 50 caracteres.";

            if (v.AnoLanzamiento < 1950 || v.AnoLanzamiento > 2100)
                return "El año de lanzamiento debe estar entre 1950 y 2100.";

            if (v.HorasJugadas < 0)
                return "Las horas jugadas no pueden ser negativas.";

            if (v.Terminado != "SI" && v.Terminado != "NO")
                return "El campo TERMINADO solo admite 'SI' o 'NO'.";

            return string.Empty;
        }
    }
}
