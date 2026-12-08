using System;
using System.Data;
using System.Web.UI.WebControls;
using BLL.Ex1;
using EntityLayer.Ex1;

namespace WebApp.Ex1
{
    /// <summary>
    /// Capa de Presentación. Toda la comunicación con los datos pasa por la BLL.
    /// </summary>
    public partial class Default : System.Web.UI.Page
    {
        private VideojuegoBLL bll = new VideojuegoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarGrid();
            }
        }

        /// <summary>
        /// Enlaza el DataTable que retorna la BLL al GridView.
        /// </summary>
        private void CargarGrid()
        {
            gvVideojuegos.DataSource = bll.Listar();
            gvVideojuegos.DataBind();
        }

        /// <summary>
        /// Evento del botón Guardar: inserta un registro nuevo o actualiza el
        /// que se está editando (si hfId tiene valor).
        /// </summary>
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Videojuego v = new Videojuego();
                v.Titulo = txtTitulo.Text.Trim();
                v.Plataforma = txtPlataforma.Text.Trim();
                v.Terminado = ddlTerminado.SelectedValue;

                int ano;
                if (!int.TryParse(txtAno.Text.Trim(), out ano))
                {
                    MostrarMensaje("El año de lanzamiento debe ser un número entero.");
                    return;
                }
                v.AnoLanzamiento = ano;

                int horas;
                if (!int.TryParse(txtHoras.Text.Trim(), out horas))
                {
                    MostrarMensaje("Las horas jugadas deben ser un número entero.");
                    return;
                }
                v.HorasJugadas = horas;

                // Validaciones de negocio (capa BLL).
                string error = bll.Validar(v);
                if (error != string.Empty)
                {
                    MostrarMensaje(error);
                    return;
                }

                if (hfId.Value == string.Empty)
                {
                    bll.Insertar(v);
                    MostrarMensaje("Videojuego registrado correctamente.");
                }
                else
                {
                    v.Id = Convert.ToInt32(hfId.Value);
                    bll.Actualizar(v);
                    MostrarMensaje("Videojuego actualizado correctamente.");
                }

                LimpiarFormulario();
                CargarGrid();
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al guardar: " + ex.Message);
            }
        }

        /// <summary>
        /// Limpia el formulario y vuelve al modo "nuevo registro".
        /// </summary>
        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            MostrarMensaje(string.Empty);
        }

        /// <summary>
        /// RowCommand: se dispara con el LinkButton "Editar" de cada fila.
        /// Carga los datos del registro seleccionado en el formulario superior.
        /// </summary>
        protected void gvVideojuegos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                try
                {
                    int id = Convert.ToInt32(e.CommandArgument);
                    CargarFormulario(id);
                }
                catch (Exception ex)
                {
                    MostrarMensaje("Error al seleccionar el registro: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// RowDeleting: se dispara con el LinkButton "Eliminar" (CommandName="Delete").
        /// </summary>
        protected void gvVideojuegos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(gvVideojuegos.DataKeys[e.RowIndex].Value);

                bll.Eliminar(id);

                // Si se estaba editando el registro eliminado, se limpia el formulario.
                if (hfId.Value == id.ToString())
                {
                    LimpiarFormulario();
                }

                CargarGrid();
                MostrarMensaje("Videojuego eliminado correctamente.");
            }
            catch (Exception ex)
            {
                MostrarMensaje("Error al eliminar: " + ex.Message);
            }
        }

        /// <summary>
        /// Busca el registro en el DataTable de la BLL y llena los controles.
        /// </summary>
        private void CargarFormulario(int id)
        {
            DataTable dt = bll.Listar();

            foreach (DataRow fila in dt.Rows)
            {
                if (Convert.ToInt32(fila["ID"]) == id)
                {
                    hfId.Value = id.ToString();
                    txtTitulo.Text = fila["TITULO"].ToString();
                    txtPlataforma.Text = fila["PLATAFORMA"].ToString();
                    txtAno.Text = fila["ANO_LANZAMIENTO"].ToString();
                    txtHoras.Text = fila["HORAS_JUGADAS"].ToString();
                    ddlTerminado.SelectedValue = fila["TERMINADO"].ToString();
                    btnGuardar.Text = "Actualizar";
                    MostrarMensaje("Editando el registro ID " + id + ". Presione Actualizar para guardar los cambios.");
                    break;
                }
            }
        }

        /// <summary>
        /// Deja los controles listos para un registro nuevo.
        /// </summary>
        private void LimpiarFormulario()
        {
            hfId.Value = string.Empty;
            txtTitulo.Text = string.Empty;
            txtPlataforma.Text = string.Empty;
            txtAno.Text = string.Empty;
            txtHoras.Text = string.Empty;
            ddlTerminado.SelectedIndex = 0;
            btnGuardar.Text = "Guardar";
        }

        private void MostrarMensaje(string texto)
        {
            lblMensaje.Text = texto;
        }
    }
}
