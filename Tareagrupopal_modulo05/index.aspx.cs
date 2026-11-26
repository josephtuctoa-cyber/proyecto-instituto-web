using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class index : System.Web.UI.Page
    {
        private readonly AtencionTopicoLN _topicoLn = new AtencionTopicoLN();
        private readonly BoticaLinqBLL _boticaBll = new BoticaLinqBLL();
        private readonly PsicologiaLinqBLL _psicologiaBll = new PsicologiaLinqBLL();
        private readonly SoporteInventarioLinqBLL _soporteBll = new SoporteInventarioLinqBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ConfigurarAutorizacionPorRol();
                CargarIndicadoresDashboard();
            }
        }

        private void ConfigurarAutorizacionPorRol()
        {
            string rolActual = Session["RolUsuario"] as string ?? "Administrador";
            lblRolActivo.Text = rolActual;

            if (Session["EstadoNotificacionCorreo"] != null)
            {
                lblEstadoCorreo.Text = Session["EstadoNotificacionCorreo"].ToString();
                pnlAlertaCorreo.Visible = true;
            }

            // Autorización programática de paneles según rol (Sesión 11)
            pnlModuloAdministrativo.Visible = (
                rolActual.Contains("Administrador") ||
                rolActual.Contains("Docente") ||
                rolActual.Contains("Soporte") ||
                rolActual.Contains("Enfermería") ||
                rolActual.Contains("Psicología"));
        }

        private void CargarIndicadoresDashboard()
        {
            try
            {
                lblTotalTopico.Text = _topicoLn.ListarAtenciones(null).Count.ToString();
                lblTotalMedicamentos.Text = _boticaBll.ListarMedicamentos().Count.ToString();
                lblTotalPsicologia.Text = _psicologiaBll.ListarAtenciones().Count.ToString();
                lblTotalBienes.Text = _soporteBll.ListarBienes().Count.ToString();
            }
            catch
            {
                // En caso de que la BD aún no esté conectada, mostrar valores base
            }
        }

        protected void loginStatusSesion_LoggingOut(object sender, LoginCancelEventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
        }
    }
}