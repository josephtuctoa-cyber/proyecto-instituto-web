using System;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class PsicologiaLinq : System.Web.UI.Page
    {
        private readonly PsicologiaLinqBLL _psicologiaBll = new PsicologiaLinqBLL();
        private readonly PersonaLN _personaLn = new PersonaLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarListado();
            }
        }

        private void CargarListado()
        {
            gvPsicologia.DataSource = _psicologiaBll.ListarAtenciones(txtFiltroDni.Text, ddlFiltroEstado.SelectedValue);
            gvPsicologia.DataBind();
        }

        protected void btnBuscarDni_Click(object sender, EventArgs e)
        {
            try
            {
                Persona p = _personaLn.ObtenerPorDni(txtDni.Text.Trim());
                if (p != null)
                {
                    txtNombres.Text = p.Nombres;
                    txtApellidos.Text = p.Apellidos;
                    MostrarAlerta(true, "Datos del estudiante recuperados desde dbo.personas mediante LINQ to SQL.");
                }
                else
                {
                    MostrarAlerta(false, "DNI no encontrado en dbo.personas. Ingrese sus nombres y apellidos para registrarlo.");
                }
            }
            catch (Exception ex)
            {
                MostrarAlerta(false, ex.Message);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            RespuestaTransaccion rpta = _psicologiaBll.RegistrarAtencion(
                txtDni.Text,
                txtNombres.Text,
                txtApellidos.Text,
                txtMotivo.Text,
                txtNotas.Text,
                ddlEstado.SelectedValue);

            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            if (rpta.EsExitosa)
            {
                txtDni.Text = string.Empty;
                txtNombres.Text = string.Empty;
                txtApellidos.Text = string.Empty;
                txtMotivo.Text = string.Empty;
                txtNotas.Text = string.Empty;
                CargarListado();
            }
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarListado();
        }

        protected void btnTodos_Click(object sender, EventArgs e)
        {
            txtFiltroDni.Text = string.Empty;
            ddlFiltroEstado.SelectedIndex = 0;
            CargarListado();
        }

        private void MostrarAlerta(bool exito, string mensaje)
        {
            lblAlerta.Text = mensaje;
            lblAlerta.CssClass = exito ? "alert alert-success d-block shadow-sm" : "alert alert-danger d-block shadow-sm";
            lblAlerta.Visible = true;
        }
    }
}
