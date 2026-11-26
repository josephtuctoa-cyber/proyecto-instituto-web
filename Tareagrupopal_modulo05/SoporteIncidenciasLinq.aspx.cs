using System;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class SoporteIncidenciasLinq : System.Web.UI.Page
    {
        private readonly SoporteInventarioLinqBLL _bll = new SoporteInventarioLinqBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarTodo();
            }
        }

        private void CargarTodo()
        {
            var bienes = _bll.ListarBienes();
            gvBienes.DataSource = bienes;
            gvBienes.DataBind();

            ddlBienIncidencia.DataSource = bienes;
            ddlBienIncidencia.DataTextField = "Descripcion";
            ddlBienIncidencia.DataValueField = "IdBien";
            ddlBienIncidencia.DataBind();

            gvIncidencias.DataSource = _bll.ListarIncidencias();
            gvIncidencias.DataBind();

            gvRequerimientos.DataSource = _bll.ListarRequerimientos();
            gvRequerimientos.DataBind();
        }

        protected void btnRegistrarBien_Click(object sender, EventArgs e)
        {
            RespuestaTransaccion rpta = _bll.RegistrarBien(
                txtCbi.Text,
                txtDescripcionBien.Text,
                txtTipoBien.Text,
                txtMarca.Text,
                "Institucional",
                null,
                ddlEstadoBien.SelectedValue,
                txtObsBien.Text);

            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            if (rpta.EsExitosa)
            {
                txtCbi.Text = string.Empty;
                txtDescripcionBien.Text = string.Empty;
                txtObsBien.Text = string.Empty;
                CargarTodo();
            }
        }

        protected void btnRegistrarIncidencia_Click(object sender, EventArgs e)
        {
            int idBien;
            if (!int.TryParse(ddlBienIncidencia.SelectedValue, out idBien))
            {
                MostrarAlerta(false, "Seleccione un bien patrimonial válido.");
                return;
            }

            RespuestaTransaccion rpta = _bll.RegistrarIncidencia(
                idBien,
                txtTipoFalla.Text,
                ddlGravedad.SelectedValue,
                txtDescIncidencia.Text,
                ddlEstadoInc.SelectedValue);

            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            if (rpta.EsExitosa)
            {
                txtTipoFalla.Text = string.Empty;
                txtDescIncidencia.Text = string.Empty;
                CargarTodo();
            }
        }

        private void MostrarAlerta(bool exito, string mensaje)
        {
            lblAlerta.Text = mensaje;
            lblAlerta.CssClass = exito ? "alert alert-success d-block shadow-sm" : "alert alert-danger d-block shadow-sm";
            lblAlerta.Visible = true;
        }
    }
}
