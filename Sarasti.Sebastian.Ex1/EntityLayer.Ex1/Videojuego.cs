using System;

namespace EntityLayer.Ex1
{
    /// <summary>
    /// Entidad que representa un registro de la tabla TBL_VIDEOJUEGOS.
    /// Esta capa NO conoce la base de datos ni la interfaz: solo transporta datos.
    /// </summary>
    public class Videojuego
    {
        private int id;
        private string titulo;
        private string plataforma;
        private int anoLanzamiento;
        private int horasJugadas;
        private string terminado;

        public Videojuego()
        {
            this.id = 0;
            this.titulo = string.Empty;
            this.plataforma = string.Empty;
            this.anoLanzamiento = 0;
            this.horasJugadas = 0;
            this.terminado = "NO";
        }

        /// <summary>Columna ID (int, identity).</summary>
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        /// <summary>Columna TITULO (varchar 100).</summary>
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }

        /// <summary>Columna PLATAFORMA (varchar 50).</summary>
        public string Plataforma
        {
            get { return plataforma; }
            set { plataforma = value; }
        }

        /// <summary>Columna ANO_LANZAMIENTO (int).</summary>
        public int AnoLanzamiento
        {
            get { return anoLanzamiento; }
            set { anoLanzamiento = value; }
        }

        /// <summary>Columna HORAS_JUGADAS (int).</summary>
        public int HorasJugadas
        {
            get { return horasJugadas; }
            set { horasJugadas = value; }
        }

        /// <summary>Columna TERMINADO (varchar 2) que guarda 'SI' o 'NO'.</summary>
        public string Terminado
        {
            get { return terminado; }
            set { terminado = value; }
        }
    }
}
