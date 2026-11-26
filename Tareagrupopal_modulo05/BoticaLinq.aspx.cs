using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class BoticaLinq : System.Web.UI.Page
    {
        private readonly BoticaLinqBLL _boticaBll = new BoticaLinqBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtFechaVencimiento.Text = DateTime.Today.AddMonths(12).ToString("yyyy-MM-dd");
                CargarMedicamentos();
            }
        }

        private void CargarMedicamentos()
        {
            gvMedicamentos.DataSource = _boticaBll.ListarMedicamentos(txtFiltroTexto.Text, ddlFiltroEstado.SelectedValue);
            gvMedicamentos.DataBind();
        }

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            int stock;
            if (!int.TryParse(txtStock.Text.Trim(), out stock))
            {
                MostrarAlerta(false, "Ingrese un valor numérico válido para el stock inicial.");
                return;
            }

            DateTime fechaVenc;
            if (!DateTime.TryParse(txtFechaVencimiento.Text.Trim(), out fechaVenc))
            {
                fechaVenc = DateTime.Today.AddMonths(12);
            }

            MedicamentoBotica med = new MedicamentoBotica
            {
                Nombre = txtNombre.Text.Trim(),
                Presentacion = txtPresentacion.Text.Trim(),
                StockActual = stock,
                FechaVencimiento = fechaVenc,
                Estado = ddlEstado.SelectedValue
            };

            RespuestaTransaccion rpta = _boticaBll.RegistrarMedicamento(med);
            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);

            if (rpta.EsExitosa)
            {
                txtNombre.Text = string.Empty;
                txtPresentacion.Text = string.Empty;
                txtStock.Text = "50";
                CargarMedicamentos();
            }
        }

        protected void btnActualizarSqlHelper_Click(object sender, EventArgs e)
        {
            int idMed, nuevoStock;
            if (!int.TryParse(txtIdMedSqlHelper.Text.Trim(), out idMed) || !int.TryParse(txtNuevoStockSqlHelper.Text.Trim(), out nuevoStock))
            {
                MostrarAlerta(false, "Ingrese un ID de medicamento y stock numéricos válidos.");
                return;
            }

            RespuestaTransaccion rpta = _boticaBll.ActualizarStockConEnterpriseLibrary(idMed, nuevoStock, ddlNuevoEstadoSqlHelper.SelectedValue);
            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            if (rpta.EsExitosa)
            {
                CargarMedicamentos();
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarMedicamentos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltroTexto.Text = string.Empty;
            ddlFiltroEstado.SelectedIndex = 0;
            CargarMedicamentos();
        }

        protected void gvMedicamentos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int idMed = Convert.ToInt32(gvMedicamentos.DataKeys[e.RowIndex].Value);
            RespuestaTransaccion rpta = _boticaBll.EliminarMedicamento(idMed);
            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            CargarMedicamentos();
        }

        private void MostrarAlerta(bool exito, string mensaje)
        {
            lblAlerta.Text = mensaje;
            lblAlerta.CssClass = exito ? "alert alert-success d-block shadow-sm" : "alert alert-danger d-block shadow-sm";
            lblAlerta.Visible = true;
        }
    }
}
